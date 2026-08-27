using BepInEx.Configuration;
using UnityEngine;

namespace RadRefinements
{
    internal class Configs
    {
        internal static ConfigEntry<bool> enableInventorySwap;
        internal static ConfigEntry<bool> enableQuickMap;
        internal static ConfigEntry<KeyCode> quickMapKey;
        internal static ConfigEntry<bool> enableCrateItemDescription;

        internal static ConfigEntry<Color> readingTextColor;
        internal static ConfigEntry<Color> compassTextColor;
        internal static ConfigEntry<Color> chipLogTextColor;
        internal static ConfigEntry<Color> clockTextColor;
        internal static ConfigEntry<Color> quadrantTextColor;
        internal static ConfigEntry<Color> sunCompassTextColor;
        internal static ConfigEntry<Color> barometerTextColor;
        internal static ConfigEntry<Color> thermometerTextColor;
        internal static ConfigEntry<Color> hygrometerTextColor;
        internal static ConfigEntry<Color> inclinometerTextColor;
        internal static ConfigEntry<Color> windCompassTextColor;
        internal static ConfigEntry<Color> anemometerTextColor;
        internal static ConfigEntry<Color> weathervaneTextColor;

        internal static ConfigEntry<bool> enableQuadrantText;
        internal static ConfigEntry<int> quadrantDecimalPlaces;
        internal static ConfigEntry<bool> enableCompassReadingHeld;
        internal static ConfigEntry<bool> enableCompassDegreesText;
        internal static ConfigEntry<bool> enableCompassCardinalText;
        internal static ConfigEntry<int> compassCardinalPrecision;
        internal static ConfigEntry<float> compassViewDist;
        internal static ConfigEntry<int> compassDecimalPlaces;
        internal static ConfigEntry<bool> enableSunCompassText;
        internal static ConfigEntry<int> sunCompassDecimalPlaces;
        internal static ConfigEntry<bool> enableClockGlobalText;
        internal static ConfigEntry<bool> enableClockLocalText;
        internal static ConfigEntry<float> clockViewDist;
        internal static ConfigEntry<bool> enableChipLogText;
        internal static ConfigEntry<float> chipLogViewDist;
        internal static ConfigEntry<int> chipLogDecimalPlaces;
        internal static ConfigEntry<bool> enableBarometerText;
        internal static ConfigEntry<float> barometerViewDist;
        internal static ConfigEntry<int> barometerDecimalPlaces;
        internal static ConfigEntry<bool> enableThermometerText;
        internal static ConfigEntry<float> thermometerViewDist;
        internal static ConfigEntry<int> thermometerDecimalPlaces;
        internal static ConfigEntry<bool> enableHygrometerText;
        internal static ConfigEntry<float> hygrometerViewDist;
        internal static ConfigEntry<int> hygrometerDecimalPlaces;
        internal static ConfigEntry<bool> enableInclinometerText;
        internal static ConfigEntry<float> inclinometerViewDist;
        internal static ConfigEntry<bool> negativeInclinometerAngles;
        internal static ConfigEntry<int> inclinometerDecimalPlaces;
        internal static ConfigEntry<bool> enableWindCompassDegreesText;
        internal static ConfigEntry<bool> enableWindCompassCardinalText;
        internal static ConfigEntry<int> windCompassCardinalPrecision;
        internal static ConfigEntry<int> windCompassDecimalPlaces;
        internal static ConfigEntry<bool> enableWindCompassPointOfSailText;
        internal static ConfigEntry<bool> enableWindCompassPointOfSailDegrees;
        internal static ConfigEntry<int> windCompassPointOfSailDecimalPlaces;
        internal static ConfigEntry<bool> enableAnemometerText;
        internal static ConfigEntry<float> anemometerViewDist;
        internal static ConfigEntry<int> anemometerDecimalPlaces;
        internal static ConfigEntry<bool> enableWeathervaneDegreesText;
        internal static ConfigEntry<bool> enableWeathervanePointOfSailText;
        internal static ConfigEntry<float> weathervaneViewDist;
        internal static ConfigEntry<int> weathervaneDecimalPlaces;
        internal static ConfigEntry<string> barometerUnits;
        internal static ConfigEntry<string> thermometerUnits;

        internal static ConfigEntry<bool> enableWoodFromContainers;
        internal static ConfigEntry<bool> enableCrateInvCountText;
        internal static ConfigEntry<KeyCode> crateInvCountTextKey;
        internal static ConfigEntry<bool> removeItemHints;
        internal static ConfigEntry<bool> enableElixirColors;
        internal static ConfigEntry<bool> enableLogbookLastSection;
        internal static ConfigEntry<bool> enableSingleClickSmoking;
        internal static ConfigEntry<bool> enableBlueTobacco;
        internal static ConfigEntry<int> bluePotencyMult;
        internal static ConfigEntry<bool> continualRow;
        internal static ConfigEntry<float> rowingNeedsMult;
        internal static ConfigEntry<float> runningNeedsMult;
        internal static ConfigEntry<float> fastSwimmingNeedsMult;
        internal static ConfigEntry<float> bilgePumpNeedsMult;

        internal static void InitializeConfigs()
        {
            var config = RR_Plugin.Instance.Config;

            enableInventorySwap = config.Bind(
                "Inventory Settings",
                "Enable inventory swap",
                true,
                "Allows you to swap the item you are holding with the item in your selected inventory slot.");
            enableQuickMap = config.Bind(
                "Inventory Settings",
                "Enable quick map",
                true,
                "On quick map key press, causes your character to hold the leftmost map that is in your inventory slots or to put it back in the inventory slot it came from.");
            quickMapKey = config.Bind(
                "Inventory Settings", 
                "Quick map key", 
                KeyCode.M, 
                "Key that retrieves or stows your map when pressed");
            enableCrateItemDescription = config.Bind(
                "Inventory Settings",
                "Enable item description in crates",
                true);


            readingTextColor = config.Bind(
                "Item Text Settings",
                "Reading text color",
                new Color(0.859f, 0.839f, 0.788f, 0.533f),
                "Changing this sets all individual instrument colors. Adjust them individually afterward as you like.");

            compassTextColor = config.Bind("Item Text Colors", "Compass text color", readingTextColor.Value);
            chipLogTextColor = config.Bind("Item Text Colors", "Chip log text color", readingTextColor.Value);
            clockTextColor = config.Bind("Item Text Colors", "Clock text color", readingTextColor.Value);
            quadrantTextColor = config.Bind("Item Text Colors", "Quadrant text color", readingTextColor.Value);
            sunCompassTextColor = config.Bind("Item Text Colors", "Sun compass text color", readingTextColor.Value);
            barometerTextColor = config.Bind("Item Text Colors", "Barometer text color", readingTextColor.Value);
            thermometerTextColor = config.Bind("Item Text Colors", "Thermometer text color", readingTextColor.Value);
            hygrometerTextColor = config.Bind("Item Text Colors", "Hygrometer text color", readingTextColor.Value);
            inclinometerTextColor = config.Bind("Item Text Colors", "Inclinometer text color", readingTextColor.Value);
            windCompassTextColor = config.Bind("Item Text Colors", "Wind compass text color", readingTextColor.Value);
            anemometerTextColor = config.Bind("Item Text Colors", "Anemometer text color", readingTextColor.Value);
            weathervaneTextColor = config.Bind("Item Text Colors", "Weathervane text color", readingTextColor.Value);

            readingTextColor.SettingChanged += (sender, args) =>
            {
                var newColor = readingTextColor.Value;
                compassTextColor.Value = newColor;
                chipLogTextColor.Value = newColor;
                clockTextColor.Value = newColor;
                quadrantTextColor.Value = newColor;
                sunCompassTextColor.Value = newColor;
                barometerTextColor.Value = newColor;
                thermometerTextColor.Value = newColor;
                hygrometerTextColor.Value = newColor;
                inclinometerTextColor.Value = newColor;
                windCompassTextColor.Value = newColor;
                anemometerTextColor.Value = newColor;
                weathervaneTextColor.Value = newColor;
            };


            enableQuadrantText = config.Bind(
                "Enable Item Texts",
                "Quadrant reading text",
                true);
            quadrantDecimalPlaces = config.Bind(
                "Item Text Settings",
                "Number of decimal places for quadrant",
                2,
                new ConfigDescription(
                    "Number of digits after the decimal.",
                    new AcceptableValueRange<int>(0, 3)));
            enableCompassReadingHeld = config.Bind(
                "Item Text Settings",
                "Compass reading text while held",
                false);
            enableCompassDegreesText = config.Bind(
                "Enable Item Texts",
                "Compass reading degrees text",
                true);
            enableCompassCardinalText = config.Bind(
                "Enable Item Texts",
                "Compass reading cardinal text",
                true);
            compassCardinalPrecision = config.Bind(
                "Item Text Settings",
                "Number of compass ordinal directions",
                16,
                new ConfigDescription(
                    "Number of ordinal directions given in the compass reading.",
                    new AcceptableValueList<int>(4, 8, 16, 32)));
            compassViewDist = config.Bind(
                "Item Text Settings",
                "Compass viewable distance",
                3f);
            compassDecimalPlaces = config.Bind(
                "Item Text Settings",
                "Number of decimal places for compass",
                0,
                new ConfigDescription(
                    "Number of digits after the decimal.",
                    new AcceptableValueRange<int>(0, 3)));
            enableSunCompassText = config.Bind(
                "Enable Item Texts",
                "Sun compass reading text",
                true);
            sunCompassDecimalPlaces = config.Bind(
                "Item Text Settings",
                "Number of decimal places for sun compass",
                1,
                new ConfigDescription(
                    "Number of digits after the decimal.",
                    new AcceptableValueRange<int>(0, 3)));
            enableClockGlobalText = config.Bind(
                "Enable Item Texts",
                "Clock global time text",
                true);
            enableClockLocalText = config.Bind(
                "Enable Item Texts",
                "Clock local time text",
                true);
            clockViewDist = config.Bind(
                "Item Text Settings",
                "Clock viewable distance",
                5f);
            enableChipLogText = config.Bind(
                "Enable Item Texts",
                "Chip log reading text",
                true);
            chipLogViewDist = config.Bind(
                "Item Text Settings",
                "Chip log viewable distance",
                5f);
            chipLogDecimalPlaces = config.Bind(
                "Item Text Settings",
                "Number of decimal places for chip log",
                1,
                new ConfigDescription(
                    "Number of digits after the decimal.",
                    new AcceptableValueRange<int>(0, 3)));
            enableBarometerText = config.Bind(
                "Enable Item Texts",
                "Barometer reading text",
                true);
            barometerViewDist = config.Bind(
                "Item Text Settings",
                "Barometer viewable distance",
                5f);
            barometerDecimalPlaces = config.Bind(
                "Item Text Settings",
                "Number of decimal places for barometer",
                1,
                new ConfigDescription(
                    "Number of digits after the decimal.",
                    new AcceptableValueRange<int>(0, 3)));
            enableThermometerText = config.Bind(
                "Enable Item Texts",
                "Thermometer reading text",
                true);
            thermometerViewDist = config.Bind(
                "Item Text Settings",
                "Thermometer viewable distance",
                5f);
            thermometerDecimalPlaces = config.Bind(
                "Item Text Settings",
                "Number of decimal places for thermometer",
                0,
                new ConfigDescription(
                    "Number of digits after the decimal.",
                    new AcceptableValueRange<int>(0, 3)));
            enableHygrometerText = config.Bind(
                "Enable Item Texts",
                "Hygrometer reading text",
                true);
            hygrometerViewDist = config.Bind(
                "Item Text Settings",
                "Hygrometer viewable distance",
                5f);
            hygrometerDecimalPlaces = config.Bind(
                "Item Text Settings",
                "Number of decimal places for hygrometer",
                0,
                new ConfigDescription(
                    "Number of digits after the decimal.",
                    new AcceptableValueRange<int>(0, 3)));
            enableInclinometerText = config.Bind(
                "Enable Item Texts",
                "Inclinometer reading text",
                true);
            inclinometerViewDist = config.Bind(
                "Item Text Settings",
                "Inclinometer viewable distance",
                5f);
            negativeInclinometerAngles = config.Bind(
                "Item Text Settings",
                "Inclinometer shows negative angles",
                false);
            inclinometerDecimalPlaces = config.Bind(
                "Item Text Settings",
                "Number of decimal places for inclinometer",
                0,
                new ConfigDescription(
                    "Number of digits after the decimal.",
                    new AcceptableValueRange<int>(0, 3)));
            enableWindCompassDegreesText = config.Bind(
                "Enable Item Texts",
                "Wind compass reading degrees text",
                true);
            enableWindCompassCardinalText = config.Bind(
                "Enable Item Texts",
                "Wind compass reading cardinal text",
                true);
            windCompassCardinalPrecision = config.Bind(
                "Item Text Settings",
                "Number of wind compass ordinal directions",
                16,
                new ConfigDescription(
                    "Number of ordinal directions given in the wind compass reading.",
                    new AcceptableValueList<int>(4, 8, 16, 32)));
            windCompassDecimalPlaces = config.Bind(
                "Item Text Settings",
                "Number of decimal places for wind compass",
                0,
                new ConfigDescription(
                    "Number of digits after the decimal.",
                    new AcceptableValueRange<int>(0, 3)));
            enableWindCompassPointOfSailText = config.Bind(
                "Enable Item Texts",
                "Wind compass point of sail reading text",
                false);
            enableWindCompassPointOfSailDegrees = config.Bind(
                "Enable Item Texts",
                "Wind compass point of sail degrees reading text",
                false);
            windCompassPointOfSailDecimalPlaces = config.Bind(
                "Item Text Settings",
                "Number of decimal places for wind compass point of sail",
                0,
                new ConfigDescription(
                    "Number of digits after the decimal.",
                    new AcceptableValueRange<int>(0, 3)));
            enableAnemometerText = config.Bind(
                "Enable Item Texts",
                "Anemometer reading text",
                true);
            anemometerViewDist = config.Bind(
                "Item Text Settings",
                "Anemometer viewable distance",
                5f);
            anemometerDecimalPlaces = config.Bind(
                "Item Text Settings",
                "Number of decimal places for anemometer",
                0,
                new ConfigDescription(
                    "Number of digits after the decimal.",
                    new AcceptableValueRange<int>(0, 3)));
            enableWeathervaneDegreesText = config.Bind(
                "Enable Item Texts",
                "Weathervane degrees reading text",
                true);
            enableWeathervanePointOfSailText = config.Bind(
                "Enable Item Texts",
                "Weathervane point of sail reading text",
                true);
            weathervaneViewDist = config.Bind(
                "Item Text Settings",
                "Weathervane viewable distance",
                5f);
            weathervaneDecimalPlaces = config.Bind(
                "Item Text Settings",
                "Number of decimal places for weathervane",
                0,
                new ConfigDescription(
                    "Number of digits after the decimal.",
                    new AcceptableValueRange<int>(0, 3)));
            barometerUnits = config.Bind(
                "Item Text Settings",
                "Barometer units",
                "inHg",
                new ConfigDescription(
                    "The units used in the barometer readings.",
                    new AcceptableValueList<string>("inHg", "hPa", "mbar", "atm")));
            thermometerUnits = config.Bind(
                "Item Text Settings",
                "Thermometer units",
                "°F",
                new ConfigDescription(
                    "The units used in the thermometer readings.",
                    new AcceptableValueList<string>("°F", "°C", "K")));

            enableWoodFromContainers = config.Bind(
                "Other Settings",
                "Enable firewood from breaking containers",
                true,
                "Allows you to get firewood by breaking containers with a knife.");
            enableCrateInvCountText = config.Bind(
                "Other Settings",
                "Enable crate total count text",
                true,
                "Enables the look text that shows the number of items in a crate.");
            crateInvCountTextKey = config.Bind(
                "Other Settings",
                "Crate inventory count text key",
                KeyCode.E,
                "Crate inventory count text will show when holding this key.");
            removeItemHints = config.Bind(
                "Other Settings",
                "Remove item hints",
                false,
                "Removes the hint text that appears when you look at a common items (e.g., knife, fishing hook).");
            enableElixirColors = config.Bind(
                "Other Settings",
                "Enable elixir colors",
                true,
                "Makes the bottles for Energy Elixir blue and Snake Oil brown.");
            enableLogbookLastSection = config.Bind(
                "Other Settings",
                "Logbook remembers last section",
                true,
                "Makes the logbook remember the last section you had open so when you reopen it, it opens to that section.");
            enableSingleClickSmoking = config.Bind(
                "Other Settings",
                "Enable single click smoking",
                false,
                "Allows you to smoke a pipe with a single click instead of having to hold the button down.");
            enableBlueTobacco = config.Bind(
                "Other Settings",
                "Increase blue tobacco potency",
                true);
            bluePotencyMult = config.Bind(
                "Other Settings",
                "Blue tobacco potency multiplier",
                6,
                "The potency multiplier of blue tobacco as compared to green tobacco.");
            continualRow = config.Bind(
                "Other Settings",
                "Row continually",
                true);
            rowingNeedsMult = config.Bind(
                "Other Settings",
                "Rowing needs reduction",
                0f,
                new ConfigDescription(
                    "The multiplier for how much to reduce food and water consumption while rowing.",
                    new AcceptableValueRange<float>(0f, 1f)));
            runningNeedsMult = config.Bind(
                "Other Settings",
                "Running needs reduction",
                0f,
                new ConfigDescription(
                    "The multiplier for how much to reduce water consumption while running.",
                    new AcceptableValueRange<float>(0f, 1f)));
            runningNeedsMult.SettingChanged += PlayerNeedsPatches.MovementNeedsPatches.UpdateMovementNeeds;

            fastSwimmingNeedsMult = config.Bind(
                "Other Settings",
                "Fast swimming needs reduction",
                0f,
                new ConfigDescription(
                    "The multiplier for how much to reduce food and water consumption while swimming fast.",
                    new AcceptableValueRange<float>(0f, 1f)));
            fastSwimmingNeedsMult.SettingChanged += PlayerNeedsPatches.MovementNeedsPatches.UpdateMovementNeeds;

            bilgePumpNeedsMult = config.Bind(
                "Other Settings",
                "Bilge pump needs reduction",
                0f,
                new ConfigDescription(
                    "The multiplier for how much to reduce the food and water consumption while using the bilge pump.",
                    new AcceptableValueRange<float>(0f, 1f)));

        }
    }
}
