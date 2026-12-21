# Third-party notices

NEXUS Remote currently has no bundled third-party runtime libraries in the Windows Host prototype.

The web client declares Next.js and React dependencies in `web/package.json`. Their licenses and transitive dependency notices are maintained by their respective projects and package metadata. The CI build installs dependencies from the npm registry and does not copy their source into the Host executable.

Before distributing a release:
- Keep dependency versions and lockfiles reviewed.
- Generate and archive a dependency inventory/SBOM.
- Preserve required notices for any dependency bundled into a distributable.
- Do not imply that the MIT license relicenses third-party components.
