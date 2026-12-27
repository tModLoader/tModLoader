{
  description = ''
    Terraria Mod Loader and modding API.
    This flake does not contain packages, it only provides devshells and utilities for using TML.
  '';

  inputs = {
    nixpkgs.url = "github:NixOS/nixpkgs/nixos-unstable";
    flake-utils.url = "github:numtide/flake-utils";
  };

  outputs = { nixpkgs, flake-utils, ... }: (let
    lib = nixpkgs.lib // flake-utils.lib;
  in ({}
    # Per architecture.
    // (lib.eachDefaultSystem (system: let
      pkgs = import nixpkgs { inherit system; };
      dotnet-sdk = with pkgs.dotnetCorePackages; combinePackages [
        # tModLoader itself currently uses .NET 8
        sdk_8_0
        # Setup and some other tools use .NET 10
        sdk_10_0
      ];

      shellPkgs = [ dotnet-sdk ];
      ldLibGfxLines = [
        (lib.makeLibraryPath [
          # X11
          pkgs.libxi
          pkgs.libx11
          pkgs.libxcursor
          pkgs.libxrandr
          pkgs.libxkbcommon
          # Wayland
          pkgs.wayland
          # OpenGL
          pkgs.libGL
          # Vulkan
          pkgs.vulkan-loader
          # Audio
          pkgs.alsa-lib
          # Input
          pkgs.udev
        ])
      ];
    in rec {

      # Dev Shells

      # Access via `nix develop .#graphical` / `nix develop .#headless`.
      devShells.default = devShells.graphical;
      devShells.headless = pkgs.mkShell {
        packages = shellPkgs;
        shellHook = ''
          echo "Headless mod development environment initialized."
          echo "Use the '#graphical' devshell if you intend to launch game clients."
        '';
      };
      devShells.graphical = pkgs.mkShell {
        packages = shellPkgs;
        shellHook = ''
          export LD_LIBRARY_PATH=${builtins.concatStringsSep ":" ldLibGfxLines}$LD_LIBRARY_PATH
          echo "Graphical mod development environment initialized!"
          echo "Use the '#headless' devshell if you are running from CI or a headless server."
        '';
      };

    }))
    # Architecture-agnostic.
    // ({
      lib = {
        
      };
    })
  ));
}
