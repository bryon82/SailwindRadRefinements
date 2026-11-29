# Changelog

All notable changes to this project will be documented in this file.

## [v1.11.0] - 2026-11-28

### Removed
- Knife's ability to cut crates and barrels into firewood as base game has added a hachet which does the same. 

## [v1.10.0] - 2026-08-27

### Added
- A configurable multiplier of how much to reduce the running water consumption rate.
- A configurable multiplier of how much to reduce the fast swimming food and water consumption rate.
- A configurable multiplier of how much to reduce the bilge pump operation food and water consumption rate.

## [v1.9.0] - 2026-08-21

### Added
- The ability to row continually instead of having to click each time you want to row.
- A configurable multiplier of how much to reduce the rowing food and water consumption rate.

### Fixed
- Removed the sculling oar testing code which was affecting the regular oar.

## [v1.8.0] - 2026-08-20

### Added
- The ability to change individual instrument type reading text color.
- Optional point of sail reading on wind compasses.
- Blue tobacco potency adjustment. Moved from BitsAndBobsRadRedux.

## [v1.7.0] - 2026-08-13

### Added
- Text to rolled maps so you can see what the map is when you look at it while it is rolled.
- Text that shows the point of sail in words and/or degrees to weathervanes from the Windicators mod.
- Config to change the color of the reading texts.

## [v1.6.3] - 2026-08-07

### Added
- Text that shows the wind speed readings of the standing anemometers from the Windicators mod.

## [v1.6.2] - 2026-08-06

### Added
- Config options to change the number of decimal places to show in reading texts by instrument type.

## [v1.6.1] - 2026-08-05

### Added
- Config options to change the units for the thermometer and barometer.

## [v1.6.0] - 2026-07-31

### Added
- Text that shows the readings of the binnacle from the Kemy's Navigation Tools mod. The inclination reading text is only viewable when the inclinometer on the binnacle is visible. The compass and inclinomter on the binnacle follow the same configuration settings as their individual components.
- Text that shows the readings of the wind compass from the Windicators mod.
- Configurations for the wind compass.

### Updated
- The reading texts from compasses now follow the lag that the compass has instead of giving instantaneous readings.

### Fixed
- Reading texts not hiding when disabling them while in game.

## [v1.5.4] - 2026-07-20

### Added
- Config to enable/disable negative angle readings on inclinometer.

## [v1.5.3] - 2026-07-20

### Fixed
- Using clock config settings for chip log instead of chip log's.

## [v1.5.2] - 2026-07-20

### Fixed
- Climate instrument field names mismatch causing continual NREs.

## [v1.5.1] - 2026-07-20

### Added
- Text that shows the speed read from the chip log. Only viewable when the bobber has been thrown, chip log is not held, and the instrument dial is visible.
- Text that shows the readings of the barometers, thermometers, and hygrometers from the Climate mod. Only viewable when the instrument dials are visible.
- Text that shows the readings of the inclinometer and bearing compass from the Kemy's Navigation Tools mod. Only viewable when the instrument dials are visible.

### Updated
- Rework of how reading texts are added and readings are managed. Uses a new component on the instrument prefabs.

## [v1.4.0] - 2026-06-21

### Added
- Removal of hint text from purchased hammers.

### Removed
- Dependency on ModSaveBackups
- Testing code left in suncompass

## [v1.3.0] - 2026-06-05

### Removed
- QuickSlots as they are now part of the base game.

### Added
- When holding suncompasses, not in shadow, and between local time 1100 and 1300, text that shows the latitude.
- Config option to enable/disable sun compass reading text.

### Fixed
- Error thrown on startup because of the function that was patched change from Update to LateUpdate in LookUI in 0.37. 

## [v1.2.0] - 2026-06-03

### Updated
- Changed the release process so hopefully some linux users will no longer have issues when unzipping the release file.

### Performance Improvements
- Changed the way the compass direction reading text is being made so they are allocating arrays each time it is called.
- Removal of various LINQ usages when not necessary.
- Remove multiple string operations on same item, instead use quick returns.
- Caching of game transform instead of finding it at every call.

## [v1.1.4] - 2025-09-15

### Added
- Ability to cut coffee and tea boxes.

## [v1.1.3] - 2025-08-26

### Added
- Ability to cut new BetterFishing lure crates.

### Fixed
- Bug that can occur with water barrels that makes them not able to be cut even though they are empty.

## [v1.1.2] - 2025-08-06

### Added
- Smoke the pipe with one activate click/press instead of holding it down. Will continue to smoke until another activate click/press or the bowl is empty. Default disabled.

## [v1.1.1] - 2025-08-06

### Added
- Empty crates and sealing nails box from BetterFishing mod can be cut by knife for firewood.

## [v1.1.0] - 2025-07-28

### Added
- Log book will now remember the last section you were in when you closed it and reopen to it.
- Configuration option to enable/disable new feature.

### Removed
- All fishing related items as they were not a QOL feature. They have been moved to their own mod Better Fishing!

## [v1.0.14] - 2025-07-14

### Added
- Faster fish will increase tension on the fishing line.
- Distinct colors to Energy Elixir (blue) and Snake Oil (brown).
- Configuration options to enable/disable new features.

## [v1.0.13] - 2025-04-12

### Added
- Text that shows all the items in a crates inventory and their respective counts. Text will only show when assigned key is held down.
- Configuration option for the key to show inventory counts.

## [v1.0.12] - 2025-04-10

### Fixed
- Bug that caused multiple FishMovement components.

## [v1.0.11] - 2025-04-10

### Fixed
- Bug that caused NREs when cutting containers.

## [v1.0.10] - 2025-04-10

### Fixed
- Bug that made the cut control text not show when looking at some cuttable containers.
- Bug that caused NREs when cutting fruit.

### Removed
- Debug logging that was used for testing.

## [v1.0.9] - 2025-04-10

### Added
- Fish move when caught instead of remaining motionless.
- Configuration option to enable/disable fish movement.

## [v1.0.8] - 2025-04-09

### Added
- Control text showing that you can cut a container to turn it into firewood.
- Configuration options to enable/disable the crate inventory count text and the ability to turn containers into firewood.
- Configuration option to disable the hint text for items. Currently only the knife and fishing hooks.

## [v1.0.7] - 2025-04-08

### Added
- The ability to break up an empty crate, tobacco box, candle box, or standard size barrel into firewood with a knife.
- Item quantity to crate look text.

## [v1.0.6] - 2025-04-04

### Added
- Disable reading text while looking through spyglass.

### Fixed
- NRE during save file load.

### Removed
- MVC files, no longer needed.

## [v1.0.5] - 2025-03-31

### Added
- Option to view compass reading text while holding compass.
- Files for MVC support.

## [v1.0.3] - 2025-03-30

### Added
- Item descriptions when looked at in a crate.

### Fixed
- Save serialization bug.

## [v1.0.2] - 2025-03-29

### Added
- Added cardinal direction text option to compass reading text with options for level of cardinal directions.

## [v1.0.1] - 2025-03-28

### Updated
- Updated to check for ModSaveBackups dependency.

## [v1.0.0] - 2025-03-28

### Added
- The ability to swap the item held with the one in the selected inventory slot.
- A quick map button which withdraws and stows the leftmost map in your inventory slots.
- Quick slot buttons which withdraws from and stows to the selected inventory slot.
- On clocks, text that shows the time on clocks in global, local, or both global and local times.
- On compasses, text that shows the direction the compass is facing in degrees.
- On quadrants when inspecting, text that shows the angle read.
- Config settings for enabling/disabling: inventory swap, quick map, quick slots, global clock text, local clock text, compass text, quadrant text.
- Config settings for setting the quick map/slots buttons.
- Config settings for the distance at which the compass and clock texts are viewable.
