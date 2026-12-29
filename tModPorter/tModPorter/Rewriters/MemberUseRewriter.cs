using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using System.Collections.Generic;
using System.Linq;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;
using static tModPorter.Rewriters.SimpleSyntaxFactory;

namespace tModPorter.Rewriters;

public class MemberUseRewriter : BaseRewriter {

	public delegate SyntaxNode RewriteMemberUse(MemberUseRewriter rw, IOperation op, IdentifierNameSyntax memberName);
	public delegate SyntaxNode RewriteMemberAssignment(MemberUseRewriter rw, AssignmentExpressionSyntax assignment);

	private static List<(string type, string name, RewriteMemberUse handler)> handlers = new();
	private static readonly List<(string type, string name, RewriteMemberAssignment handler)> assignmentHandlers = [];

	public static void RefactorInstanceMember(string type, string name, RewriteMemberUse handler) => handlers.Add((type, name, handler));
	public static void RefactorInstanceMember(string type, string name, AddComment comment) => RefactorInstanceMember(type, name, (_, _, n) => comment.Apply(n));

	public static void RefactorStaticMember(string type, string name, RewriteMemberUse handler) => handlers.Add((type, name, handler));
	public static void RefactorStaticMember(string type, string name, AddComment comment) => RefactorStaticMember(type, name, (_, _, n) => comment.Apply(n));

	public static void RefactorMemberAssignment(string type, string name, RewriteMemberAssignment handler) => assignmentHandlers.Add((type, name, handler));

	public override SyntaxNode VisitAssignmentExpression(AssignmentExpressionSyntax node) {
		if (base.VisitAssignmentExpression(node) is SyntaxNode result && result != node)
			return result;

		var member = node.Left is ElementAccessExpressionSyntax elementAccess ? elementAccess.Expression : node.Left;
		var memberName = member.GetLastToken().ValueText;
		if (!assignmentHandlers.Any(x => x.name == memberName) || model.GetSymbolInfo(member).Symbol?.ContainingType is not { } type)
			return node;

		var handler = assignmentHandlers.SingleOrDefault(x => x.name == memberName && type.InheritsFrom(x.type));
		if (handler == default)
			return node;

		return handler.handler.Invoke(this, node);
	}

	public override SyntaxNode VisitIdentifierName(IdentifierNameSyntax node) {
		if (!IdentifierNameInvalid(node, out var op, out var targetType, out bool isInvoke) || isInvoke)
			return node;

		if (op == null && !IsWriteToGetOnlyProperty(node, out op, out targetType))
			return node;

		if (targetType == null)
			targetType = model.GetEnclosingSymbol(node.SpanStart).ContainingType;

		var nameToken = node.Identifier;
		var handler = handlers.SingleOrDefault(h => nameToken.Text == h.name && targetType.InheritsFrom(h.type));
		if (handler == default)
			return node;

		return handler.handler.Invoke(this, op, node);
	}

	// Writes to a get-only property leave the name without a symbol, but the member access itself still binds
	private bool IsWriteToGetOnlyProperty(IdentifierNameSyntax node, out IOperation op, out ITypeSymbol targetType) {
		op = null;
		targetType = null;
		if (node.Parent is not MemberAccessExpressionSyntax memberAccess || memberAccess.Name != node || !IsWriteTarget(memberAccess))
			return false;

		if (model.GetSymbolInfo(node).CandidateSymbols is not [IPropertySymbol { SetMethod: null }])
			return false;

		op = model.GetOperation(memberAccess);
		targetType = model.GetTypeInfo(memberAccess.Expression).Type;
		return op != null;
	}

	private static bool IsWriteTarget(ExpressionSyntax expr) => expr.Parent switch {
		AssignmentExpressionSyntax assign => assign.Left == expr,
		PrefixUnaryExpressionSyntax unary => unary.IsKind(SyntaxKind.PreIncrementExpression) || unary.IsKind(SyntaxKind.PreDecrementExpression),
		PostfixUnaryExpressionSyntax unary => unary.IsKind(SyntaxKind.PostIncrementExpression) || unary.IsKind(SyntaxKind.PostDecrementExpression),
		_ => false
	};

	public static RewriteMemberUse DamageTypeField(string className, string comment = null) => (rw, op, memberName) => {
		var damageClassExpr = MemberAccessExpression(rw.UseType("Terraria.ModLoader.DamageClass"), className);

		if (op.Parent is IAssignmentOperation assign && assign.Target == op) {
			var expr = assign.Syntax;
			if (assign.Value is not ILiteralOperation { ConstantValue.Value: bool constantValue })
				return memberName.WithBlockComment("Suggestion: DamageType = ..."); // some other literal assignment

			if (!constantValue) { // = false
				rw.RegisterAction(assign.Syntax, n => n.WithBlockComment("Suggestion: Remove. See Item.DamageType"));
				return memberName;
			}

			rw.RegisterAction(assign.Value.Syntax, n => damageClassExpr.WithTriviaFrom(n).WithBlockComment(comment));
			return memberName.WithIdentifier("DamageType");
		}
		else { // plain identifier or member access
			
			var rootExpr = (ExpressionSyntax)op.Syntax;
			rw.RegisterAction<ExpressionSyntax>(rootExpr, n => InvocationExpression(n.WithoutTrivia(), damageClassExpr).WithTriviaFrom(n));
			return memberName.WithIdentifier("CountsAsClass");
		}
	};

	public static RewriteMemberUse DamageModifier(string className, string methodName, string subMember = null) => (rw, op, memberName) => {
		var damageClassExpr = MemberAccessExpression(rw.UseType("Terraria.ModLoader.DamageClass"), className);

		var rootExpr = (ExpressionSyntax)op.Syntax;
		rw.RegisterAction<ExpressionSyntax>(rootExpr, n => {
			n = InvocationExpression(n.WithoutTrivia(), damageClassExpr).WithTriviaFrom(n);
			if (subMember != null)
				n = MemberAccessExpression(n.WithoutTrivia(), subMember).WithTriviaFrom(n);

			return n;
		});

		return memberName.WithIdentifier(methodName);
	};

	public static RewriteMemberUse ExtraJumpField(string extraJumpName, string stateFieldName) => (rw, op, memberName) => {
		var extraJumpExpr = MemberAccessExpression(rw.UseType("Terraria.ModLoader.ExtraJump"), extraJumpName);

		var rootExpr = (ExpressionSyntax)op.Syntax;
		rw.RegisterAction<ExpressionSyntax>(rootExpr, n => {
			n = InvocationExpression(n.WithoutTrivia(), extraJumpExpr).WithTriviaFrom(n);
			n = MemberAccessExpression(n.WithoutTrivia(), stateFieldName).WithTriviaFrom(n);
			return n;
		});

		memberName = memberName.WithIdentifier("GetJumpState");

		if (op.Parent is IAssignmentOperation assign && assign.Target == op) {
			if (stateFieldName == "Active") {
				rw.RegisterAction(assign.Syntax, n => n.WithBlockComment("Suggestion: Remove. Active cannot be assigned a value."));
				return memberName;
			}

			if (stateFieldName == "Enabled") {
				rw.RegisterAction(assign.Syntax, n => n.WithBlockComment("Suggestion: Call Enable() if setting this to true, otherwise call Disable()."));
				return memberName;
			}

			var expr = assign.Syntax;
			if (assign.Value is not ILiteralOperation { ConstantValue.Value: bool })
				return memberName.WithBlockComment($"Suggestion: Player.GetJumpState(ExtraJump.{extraJumpName}).{stateFieldName} = ..."); // some other literal assignment
		}

		return memberName;
	};

	public static SyntaxNode RewriteMinionSlotAssignment(MemberUseRewriter rw, AssignmentExpressionSyntax node)
	{
		if (rw.model.GetTypeInfo(node.Left).Type?.SpecialType != SpecialType.System_Int32 || rw.model.GetTypeInfo(node.Right).Type?.SpecialType != SpecialType.System_Single)
			return node;

		if (node.IsKind(SyntaxKind.SimpleAssignmentExpression) && node.Right is LiteralExpressionSyntax { Token.Value: float slots } && float.IsInteger(slots) && slots >= int.MinValue && slots < int.MaxValue)
			return node.WithRight(LiteralExpression(SyntaxKind.NumericLiteralExpression, Literal((int)slots)).WithTriviaFrom(node.Right));

		return node.WithBlockComment("Suggestion: If this minion is paired or multi-segmented, assign an integer minion cost to one and leave the rest as 0");
	}

	public static SyntaxNode RewriteSelectedItemAssignment(MemberUseRewriter rw, IOperation op, IdentifierNameSyntax memberName)
	{
		// selectedItem is now get-only, vanilla replaced 'selectedItem = x' with 'selectedItemState.Select(x)'
		if (memberName.Parent is not MemberAccessExpressionSyntax memberAccess || !IsWriteTarget(memberAccess))
			return memberName;

		if (memberAccess.Parent is not AssignmentExpressionSyntax assign || !assign.IsKind(SyntaxKind.SimpleAssignmentExpression)) {
			rw.RegisterAction(memberAccess.Parent, n => n.WithBlockComment("Suggestion: selectedItem is read-only, use selectedItemState.Select(...)"));
			return memberName;
		}

		rw.RegisterAction<AssignmentExpressionSyntax>(assign, n =>
			InvocationExpression(MemberAccessExpression(((MemberAccessExpressionSyntax)n.Left).Expression.WithoutTrivia(), "selectedItemState"), "Select", n.Right.WithoutTrivia()).WithTriviaFrom(n)
				.WithBlockComment("Note: Select is buffered, selectedItem won't change until the next update"));
		return memberName;
	}

	public static SyntaxNode RewriteIsJourneyMode(MemberUseRewriter rw, IOperation op, IdentifierNameSyntax memberName)
	{
		// memberName corresponds to the identifier "GameModeInfo" in an expression like Main.GameModeInfo.IsJourneyMode
		if (memberName.Parent is MemberAccessExpressionSyntax innerAccess && innerAccess.Parent is MemberAccessExpressionSyntax outerAccess) {
			if (outerAccess.Name.Identifier.Text == "IsJourneyMode") {
				// Replace the outer access (Main.GameModeInfo.IsJourneyMode) with Main.IsJourneyMode
				rw.RegisterAction<MemberAccessExpressionSyntax>(outerAccess, n =>
					MemberAccessExpression(innerAccess.Expression.WithoutTrivia(), "IsJourneyMode").WithTriviaFrom(n)
				);
			}
		}
		return memberName;
	}
}
