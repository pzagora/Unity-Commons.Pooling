# Changelog

All notable changes to this package are documented here. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and this package adheres to Semantic Versioning.

## [1.2.0]

### Added

- In the editor, each pool's parent object lists the pool's instances in the inspector as a read-only list, active ones first, with the time until disposal while the pool is unused. Clicking an instance highlights it in the Hierarchy. The inspector component is added at runtime, never saved, and does not exist in builds.
- `GenericObjectPool.Instances` lists every instance the pool created with its status, and `SecondsUntilDisposal` reports the time left before an unused pool disposes itself.

## [1.1.0]

### Fixed

- Disposing a component pool, including the automatic disposal after its time to live, now destroys each pooled instance's GameObject instead of only the component, so no empty objects are left behind. Already destroyed instances are skipped.

## [1.0.7]

### Fixed

- Match the shared inspector gutters on Pool Settings assets.

## [1.0.6]

### Fixed

- Apply the shared inspector layout to Pool Settings assets.

## [1.0.5]

### Changed
- Re-signed under the renamed Unity organization: the package signature now names **zagora.dev** (previously p_zagora). No code changes.

## [1.0.4]

### Changed
- Published packages are signed with the zagora.dev Unity organization (Unity Package Manager CLI in the publish workflow), so Unity 6.3+ no longer warns that the package has no signature.

## [1.0.3]

### Changed
- Dependencies are declared as versions instead of git URLs, so they resolve from the zagora.dev UPM registry (`https://upm.zagora.dev`) and install automatically; UniTask comes from OpenUPM.
- Installation instructions use the registry.

## [1.0.2]

### Added
- `documentationUrl`, `changelogUrl` and `licensesUrl` in `package.json`, so Package Manager links to the README, CHANGELOG and LICENSE on GitHub.

## [1.0.1]

### Added
- Author metadata in `package.json`.
- Declared the Unity Commons dependency in `package.json`.

## [1.0.0]

### Added
- Initial release, extracted from Unity Commons: `GenericObjectPool<T>` for reusing instances without per-frame allocation, and `PoolSettings` for sharing pool sizing as an asset. Compiles into the `Commons` assembly via an assembly definition reference, so it requires Unity Commons.
