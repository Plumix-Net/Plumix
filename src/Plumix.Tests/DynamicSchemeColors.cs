using Plumix.Material;
using Plumix.UI;
using Xunit;

namespace Plumix.Tests;

// The colors that Dart's material_color_utilities 0.13.0 computes with
// MaterialDynamicColors.<role>.getArgb(DynamicScheme) for the schemes that material_ui/test/color_scheme_test.dart
// builds. Every scheme is one row of rrggbb values in the order of the Roles table.
internal static class DynamicSchemeColors
{
    private static readonly (string Name, Func<ColorScheme, Color> Get)[] Roles =
    [
        (nameof(ColorScheme.Primary), scheme => scheme.Primary),
        (nameof(ColorScheme.OnPrimary), scheme => scheme.OnPrimary),
        (nameof(ColorScheme.PrimaryContainer), scheme => scheme.PrimaryContainer),
        (nameof(ColorScheme.OnPrimaryContainer), scheme => scheme.OnPrimaryContainer),
        (nameof(ColorScheme.PrimaryFixed), scheme => scheme.PrimaryFixed),
        (nameof(ColorScheme.PrimaryFixedDim), scheme => scheme.PrimaryFixedDim),
        (nameof(ColorScheme.OnPrimaryFixed), scheme => scheme.OnPrimaryFixed),
        (nameof(ColorScheme.OnPrimaryFixedVariant), scheme => scheme.OnPrimaryFixedVariant),
        (nameof(ColorScheme.Secondary), scheme => scheme.Secondary),
        (nameof(ColorScheme.OnSecondary), scheme => scheme.OnSecondary),
        (nameof(ColorScheme.SecondaryContainer), scheme => scheme.SecondaryContainer),
        (nameof(ColorScheme.OnSecondaryContainer), scheme => scheme.OnSecondaryContainer),
        (nameof(ColorScheme.SecondaryFixed), scheme => scheme.SecondaryFixed),
        (nameof(ColorScheme.SecondaryFixedDim), scheme => scheme.SecondaryFixedDim),
        (nameof(ColorScheme.OnSecondaryFixed), scheme => scheme.OnSecondaryFixed),
        (nameof(ColorScheme.OnSecondaryFixedVariant), scheme => scheme.OnSecondaryFixedVariant),
        (nameof(ColorScheme.Tertiary), scheme => scheme.Tertiary),
        (nameof(ColorScheme.OnTertiary), scheme => scheme.OnTertiary),
        (nameof(ColorScheme.TertiaryContainer), scheme => scheme.TertiaryContainer),
        (nameof(ColorScheme.OnTertiaryContainer), scheme => scheme.OnTertiaryContainer),
        (nameof(ColorScheme.TertiaryFixed), scheme => scheme.TertiaryFixed),
        (nameof(ColorScheme.TertiaryFixedDim), scheme => scheme.TertiaryFixedDim),
        (nameof(ColorScheme.OnTertiaryFixed), scheme => scheme.OnTertiaryFixed),
        (nameof(ColorScheme.OnTertiaryFixedVariant), scheme => scheme.OnTertiaryFixedVariant),
        (nameof(ColorScheme.Error), scheme => scheme.Error),
        (nameof(ColorScheme.OnError), scheme => scheme.OnError),
        (nameof(ColorScheme.ErrorContainer), scheme => scheme.ErrorContainer),
        (nameof(ColorScheme.OnErrorContainer), scheme => scheme.OnErrorContainer),
        (nameof(ColorScheme.Background), scheme => scheme.Background),
        (nameof(ColorScheme.OnBackground), scheme => scheme.OnBackground),
        (nameof(ColorScheme.Surface), scheme => scheme.Surface),
        (nameof(ColorScheme.SurfaceDim), scheme => scheme.SurfaceDim),
        (nameof(ColorScheme.SurfaceBright), scheme => scheme.SurfaceBright),
        (nameof(ColorScheme.SurfaceContainerLowest), scheme => scheme.SurfaceContainerLowest),
        (nameof(ColorScheme.SurfaceContainerLow), scheme => scheme.SurfaceContainerLow),
        (nameof(ColorScheme.SurfaceContainer), scheme => scheme.SurfaceContainer),
        (nameof(ColorScheme.SurfaceContainerHigh), scheme => scheme.SurfaceContainerHigh),
        (nameof(ColorScheme.SurfaceContainerHighest), scheme => scheme.SurfaceContainerHighest),
        (nameof(ColorScheme.OnSurface), scheme => scheme.OnSurface),
        (nameof(ColorScheme.SurfaceVariant), scheme => scheme.SurfaceVariant),
        (nameof(ColorScheme.OnSurfaceVariant), scheme => scheme.OnSurfaceVariant),
        (nameof(ColorScheme.Outline), scheme => scheme.Outline),
        (nameof(ColorScheme.OutlineVariant), scheme => scheme.OutlineVariant),
        (nameof(ColorScheme.Shadow), scheme => scheme.Shadow),
        (nameof(ColorScheme.Scrim), scheme => scheme.Scrim),
        (nameof(ColorScheme.InverseSurface), scheme => scheme.InverseSurface),
        (nameof(ColorScheme.OnInverseSurface), scheme => scheme.OnInverseSurface),
        (nameof(ColorScheme.InversePrimary), scheme => scheme.InversePrimary),
    ];

    // Orange, light, standard contrast.
    public static readonly string[] Orange =
    [
        // TonalSpot
        "855318ffffffffdcbe693c00ffdcbefdb9752c1600693c00725a42ffffffffdcbe59422cffdcbee1c1a429180659422c"
            + "58633affffffdce8b4414b24dce8b4c0cc9a161e01414b24ba1a1affffffffdad693000afff8f5211a14fff8f5e6d7cd"
            + "fff8f5fffffffff1e7faebe0f4e5dbefe0d5211a14f2dfd151453a837468d5c3b5000000000000372f28fdeee3fdb975",
        // Fidelity
        "8b5000ffffffff9800653900ffdcbeffb8702c1600693c00815524ffffffffc3897a4e1effdcbef6bb812c1600663d0e"
            + "006689ffffff00befd004964c3e8ff79d1ff001e2c004c68ba1a1affffffffdad693000afff8f5231a11fff8f5e9d7c9"
            + "fff8f5fffffffff1e7fdebdcf7e5d7f1dfd1231a11f8dec8554434887361dbc2ad000000000000392e25ffeee1ffb870",
        // Monochrome
        "000000e2e2e23b3b3bffffff5e5e5e474747ffffffe2e2e25e5e5effffffd4d4d41b1b1bc6c6c6ababab1b1b1b3b3b3b"
            + "3b3b3be2e2e2747474ffffff5e5e5e474747ffffffe2e2e2ba1a1affffffffdad6410002f9f9f91b1b1bf9f9f9dadada"
            + "f9f9f9fffffff3f3f3eeeeeee8e8e8e2e2e21b1b1be2e2e2474747777777c6c6c6000000000000303030f1f1f1c6c6c6",
        // Neutral
        "6e5b49fffffff8dec8554333f8dec8dbc2ad26190b554333695c51fffffff2dfd151453af2dfd1d5c3b5231a1151453a"
            + "725a42ffffffffdcbe59422cffdcbee1c1a429180659422cba1a1affffffffdad693000afff8f51e1b19fff8f5e0d9d5"
            + "fff8f5fffffffaf2eef4ece9eee7e3e8e1dd1e1b19e8e1dd4a46437b7673ccc5c200000000000033302df7efebdbc2ad",
        // Vibrant
        "8b5000ffffffffdcbe693c00ffdcbeffb8702c1600693c00765930ffffffffddb35c421affddb3e7c08e2918005c421a"
            + "765a1affffffffdea25c4201ffdea2e7c1772619005c4201ba1a1affffffffdad693000afff8f525190efff8f5ecd6c4"
            + "fff8f5fffffffff1e7ffeadafbe4d2f5dfcc25190ef8dec8554333887361dbc2ad0000000000003b2e22ffeee1ffb870",
        // Expressive
        "6b5293ffffffecdcff523a7aecdcffd5baff250a4c523a7a626033ffffffe9e5ac4a481de9e5acccc9921e1d004a481d"
            + "765a1affffffffdea25c4201ffdea2e7c1772619005c4201ba1a1affffffffdad693000afff8f3211b10fff8f3e6d8c7"
            + "fff8f3fffffffff2e2faecdaf4e6d5efe0cf211b10f3e0c552453284755fd6c4aa000000000000372f24fdefddd5baff",
        // Content
        "8b5000ffffffff9800653900ffdcbeffb8702c1600693c00815524ffffffffc3897a4e1effdcbef6bb812c1600663d0e"
            + "5a6400ffffffaaba18404800dced4ec0d0331a1e00444b00ba1a1affffffffdad693000afff8f5231a11fff8f5e9d7c9"
            + "fff8f5fffffffff1e7fdebdcf7e5d7f1dfd1231a11f8dec8554434887361dbc2ad000000000000392e25ffeee1ffb870",
        // Rainbow
        "8b5000ffffffffdcbe693c00ffdcbeffb8702c1600693c00725a42ffffffffdcbe59422cffdcbee1c1a429180659422c"
            + "58633affffffdce8b4414b24dce8b4c0cc9a161e01414b24ba1a1affffffffdad693000af9f9f91b1b1bf9f9f9dadada"
            + "f9f9f9fffffff3f3f3eeeeeee8e8e8e2e2e21b1b1be2e2e2474747777777c6c6c6000000000000303030f1f1f1ffb870",
        // FruitSalad
        "9c404bffffffffdadb7d2934ffdadbffb2b740000d7d29348f4a50ffffffffdadb723339ffdadbffb2b73b0810723339"
            + "855318ffffffffdcbe693c00ffdcbefdb9752c1600693c00ba1a1affffffffdad693000afff8f525190efff8f5ecd6c4"
            + "fff8f5fffffffff1e7ffeadafbe4d2f5dfcc25190effdcbe59422c8d7259e1c1a40000000000003b2e22ffeee1ffb2b7",
    ];

    // Blue, light, high contrast.
    public static readonly string[] BlueLightHighContrast =
    [
        // TonalSpot
        "002e51ffffff1c4b77ffffff1c4b7700345cffffffffffff212d3cffffff3e4a5affffff3e4a5a273443ffffffffffff"
            + "362543ffffff554262ffffff5542623d2b4affffffffffff600004ffffff98000afffffff8f9ff191c20f8f9ffb7b9be"
            + "f8f9ffffffffeff0f7e1e2e8d2d4dac4c6cc000000dfe2eb000000282c334549500000000000002e3135ffffffa0cafd",
        // Fidelity
        "002e51ffffff004b81ffffff004b8100345cffffffffffff062e4fffffff2b4b6effffff2b4b6e103456ffffffffffff"
            + "462300ffffff713c00ffffff713c00502900ffffffffffff600004ffffff98000afffffff8f9ff181c22f8f9ffb5b9c0"
            + "f8f9ffffffffeef1f9dfe2ead1d4dcc3c6ce000000dbe3f0000000252d37424a550000000000002d3137ffffff9ecaff",
        // Monochrome
        "000000ffffff3b3b3bffffff494949333333ffffffffffff2c2c2cffffff494949ffffff494949333333ffffffffffff"
            + "2c2c2cffffff494949ffffff494949333333ffffffffffff600004ffffff98000afffffff9f9f91b1b1bf9f9f9b9b9b9"
            + "f9f9f9fffffff1f1f1e2e2e2d4d4d4c6c6c6000000e2e2e20000002c2c2c494949000000000000303030ffffffc6c6c6",
        // Neutral
        "252d37ffffff424a55ffffff424a552b333effffffffffff282c33ffffff454950ffffff4549502e333affffffffffff"
            + "212d3cffffff3e4a5affffff3e4a5a273443ffffffffffff600004ffffff98000afffffffbf9fa1b1b1dfbf9fabab8b9"
            + "fbf9fafffffff2f0f1e4e2e3d6d4d5c8c6c7000000e4e2e30000002c2c2d49494a000000000000303031ffffffbfc7d5",
        // Vibrant
        "002e51ffffff004b81ffffff004b8100345cffffffffffff1f2b48ffffff3d4967ffffff3d496726324fffffffffffff"
            + "252755ffffff424574ffffff4245742c2e5cffffffffffff600004ffffff98000afffffff8f9ff161c24f8f9ffb3b9c4"
            + "f8f9ffffffffebf1fddde3eecfd5e0c1c7d2000000dbe3f1000000252d37424a550000000000002b3139ffffff9ecaff",
        // Expressive
        "193200ffffff325113ffffff3251131d3a00ffffffffffff412236ffffff613e54ffffff613e5448283dffffffffffff"
            + "162b55ffffff354874ffffff3548741e315cffffffffffff600004ffffff98000afffffffaf8ff191b23faf8ffb7b8c2"
            + "faf8ffffffffeff0fae1e2ecd3d4dec5c6d0000000dfe2f2000000282c384549560000000000002e3038ffffffacd285",
        // Content
        "002e51ffffff004b81ffffff004b8100345cffffffffffff062e4fffffff2b4b6effffff2b4b6e103456ffffffffffff"
            + "4c0068ffffff6f268dffffff6f268d560174ffffffffffff600004ffffff98000afffffff8f9ff181c22f8f9ffb5b9c0"
            + "f8f9ffffffffeef1f9dfe2ead1d4dcc3c6ce000000dbe3f0000000252d37424a550000000000002d3137ffffff9ecaff",
        // Rainbow
        "002e51ffffff004b81ffffff004b8100345cffffffffffff212d3cffffff3e4a5affffff3e4a5a273443ffffffffffff"
            + "362543ffffff554262ffffff5542623d2b4affffffffffff600004ffffff98000afffffff9f9f91b1b1bf9f9f9b9b9b9"
            + "f9f9f9fffffff1f1f1e2e2e2d4d4d4c6c6c6000000e2e2e20000002c2c2c494949000000000000303030ffffff9ecaff",
        // FruitSalad
        "003235ffffff005257ffffff00525700393dffffffffffff003235ffffff005257ffffff00525700393dffffffffffff"
            + "002e51ffffff1c4b77ffffff1c4b7700345cffffffffffff600004ffffff98000afffffff8f9ff161c24f8f9ffb3b9c4"
            + "f8f9ffffffffebf1fddde3eecfd5e0c1c7d2000000d7e3f7000000212d3c3e4a5a0000000000002b3139ffffff4dd9e3",
    ];

    // Blue, dark, high contrast.
    public static readonly string[] BlueDarkHighContrast =
    [
        // TonalSpot
        "e8f0ff0000009cc6f9000c1bd1e4ffa0cafd000000001225e8f0ff000000b7c4d7010c1ad7e3f7bbc7db000000051220"
            + "faebff000000d2bae0140420f2daffd6bee40000001a0926ffece9000000ffaea4220001111418e1e2e8111418111418"
            + "4d50550000001d20242e3135393c4044474cffffff43474effffffecf0f9bfc3cb000000000000e1e2e80000001b4a76",
        // Fidelity
        "e8f0ff00000097c6ff000c1bd1e4ff9ecaff000000001225e8f0ff000000a5c5ee000c1bd1e4ffa9c9f2000000001225"
            + "ffede1000000ffb270170700ffdcc2ffb77b0000001f0c00ffece9000000ffaea42200010f1419dfe2ea0f14190f1419"
            + "4c50570000001c20262d3137383c4243474dffffff404752ffffffe9f0febbc3d0000000000000dfe2ea000000004a7f",
        // Monochrome
        "ffffff000000d4d4d4000000dededec2c2c20000000b0b0bf0f0f0000000c2c2c20b0b0bdededec2c2c20000000b0b0b"
            + "f0f0f0000000c2c2c2000000dededec2c2c20000000b0b0bffece9000000ffaea4220001131313e2e2e2131313131313"
            + "5050500000001f1f1f3030303b3b3b474747ffffff474747fffffff0f0f0c2c2c2000000000000e2e2e2000000484848",
        // Neutral
        "e8f0ff000000bbc3d1040c15dbe3f1bfc7d500000009121becf0f9000000bfc3cb070c11dfe2ebc3c7cf0000000d1117"
            + "e8f0ff000000b7c4d7010c1ad7e3f7bbc7db000000051220ffece9000000ffaea4220001131314e4e2e3131314131314"
            + "5050510000001f1f213030313b3b3c474748ffffff474748fffffff2eff0c4c2c3000000000000e4e2e3000000404954",
        // Vibrant
        "e8f0ff00000097c6ff000c1bd1e4ff9ecaff000000001225ecefff000000b6c2e6000a24d9e2ffbac6ea00000003102c"
            + "f0eeff000000bcbef5030334e1e0ffc0c2fa000000080a39ffece9000000ffaea42200010d141cdde3ee0d141c0d141c"
            + "4a505a0000001a20282b3139363c45414750ffffff3f4753ffffffe8f0ffbbc3d1000000000000dde3ee000000004a7f",
        // Expressive
        "d4fdab000000a8ce81040e00c7ef9eacd285000000071400ffebf4000000e4b5d01b0314ffd8ede8b9d400000022071a"
            + "ecefff000000afc2f5000a24d9e2ffb3c6f9000000000f30ffece9000000ffaea422000111131ae1e2ec11131a11131a"
            + "4e50580000001d1f272e3038393b4344464fffffff424654ffffffecefffbec2d2000000000000e1e2ec000000315012",
        // Content
        "e8f0ff00000097c6ff000c1bd1e4ff9ecaff000000001225e8f0ff000000a5c5ee000c1bd1e4ffa9c9f2000000001225"
            + "feeaff000000ebacff190025f9d8ffecb1ff000000220031ffece9000000ffaea42200010f1419dfe2ea0f14190f1419"
            + "4c50570000001c20262d3137383c4243474dffffff404752ffffffe9f0febbc3d0000000000000dfe2ea000000004a7f",
        // Rainbow
        "e8f0ff00000097c6ff000c1bd1e4ff9ecaff000000001225e8f0ff000000b7c4d7010c1ad7e3f7bbc7db000000051220"
            + "faebff000000d2bae0140420f2daffd6bee40000001a0926ffece9000000ffaea4220001131313e2e2e2131313131313"
            + "5050500000001f1f1f3030303b3b3b474747ffffff474747fffffff0f0f0c2c2c2000000000000e2e2e2000000004a7f",
        // FruitSalad
        "c1faff00000047d5df000e0f77f5ff4dd9e3000000001416c1faff0000007cd0d7000e0f9df0f780d4db000000001416"
            + "e8f0ff0000009cc6f9000c1bd1e4ffa0cafd000000001225ffece9000000ffaea42200010d141cdde3ee0d141c0d141c"
            + "4a505a0000001a20282b3139363c45414750ffffff3b4858ffffffe8f0ffb7c4d7000000000000dde3ee000000005055",
    ];

    // Blue, light, medium contrast.
    public static readonly string[] BlueLightMediumContrast =
    [
        // TonalSpot
        "003862ffffff46709effffff46709e2b5784ffffffffffff2b3746ffffff616e7fffffff616e7f495666ffffffffffff"
            + "412f4effffff7a6587ffffff7a6587614d6effffffffffff740006ffffffcf2c27fffffff8f9ff191c20f8f9ffc4c6cc"
            + "f8f9fffffffff2f3fae6e8eedbdde3d0d1d70e1116dfe2eb32363d4e535a696d750000000000002e3135eff0f7a0cafd",
        // Fidelity
        "003862ffffff0070bcffffff0070bc005794ffffffffffff153859ffffff506f94ffffff506f9437577affffffffffff"
            + "552b00ffffffa55a00ffffffa55a00824500ffffffffffff740006ffffffcf2c27fffffff8f9ff181c22f8f9ffc3c6ce"
            + "f8f9fffffffff1f3fce5e8f0dadde5ced2d90d1117dbe3f02f37414b535e666e790000000000002d3137eef1f99ecaff",
        // Monochrome
        "000000e2e2e23b3b3bffffff5e5e5e474747ffffffffffff363636ffffff6d6d6dffffff6d6d6d555555ffffffffffff"
            + "363636f5f5f56d6d6dffffff5e5e5e474747ffffffffffff740006ffffffcf2c27fffffff9f9f91b1b1bf9f9f9c6c6c6"
            + "f9f9f9fffffff3f3f3e8e8e8ddddddd1d1d1111111e2e2e23636365252526d6d6d000000000000303030f1f1f1c6c6c6",
        // Neutral
        "2f3742ffffff656e7affffff656e7a4d5561ffffffffffff32363dffffff696d75ffffff696d7551555cffffffffffff"
            + "2b3746ffffff616e7fffffff616e7f495666ffffffffffff740006ffffffcf2c27fffffffbf9fa1b1b1dfbf9fac8c6c7"
            + "fbf9fafffffff5f3f4eae7e9dedcddd3d1d2111112e4e2e33636375252536d6d6e000000000000303031f2f0f1bfc7d5",
        // Vibrant
        "003862ffffff0070bcffffff0070bc005794ffffffffffff293653ffffff606d8dffffff606d8d485473ffffffffffff"
            + "2f3260ffffff67699bffffff67699b4e5081ffffffffffff740006ffffffcf2c27fffffff8f9ff161c24f8f9ffc1c7d2"
            + "f8f9ffffffffeef4ffe3e8f4d7dde8ccd2dd0b1219dbe3f12f37424b535f656e7a0000000000002b3139ebf1fd9ecaff",
        // Expressive
        "203e01ffffff557734ffffff5577343d5d1effffffffffff4c2c41ffffff886179ffffff8861796e4a60ffffffffffff"
            + "21355fffffff5a6c9affffff5a6c9a415480ffffffffffff740006ffffffcf2c27fffffffaf8ff191b23faf8ffc5c6d0"
            + "faf8fffffffff2f3fde7e7f2dbdce6d0d1db0f1118dfe2f23236424e5260696d7b0000000000002e3038eff0faacd285",
        // Content
        "003862ffffff0070bcffffff0070bc005794ffffffffffff153859ffffff506f94ffffff506f9437577affffffffffff"
            + "5a0878ffffff974db4ffffff974db47c339affffffffffff740006ffffffcf2c27fffffff8f9ff181c22f8f9ffc3c6ce"
            + "f8f9fffffffff1f3fce5e8f0dadde5ced2d90d1117dbe3f02f37414b535e666e790000000000002d3137eef1f99ecaff",
        // Rainbow
        "003862ffffff2470b3ffffff2470b3005794ffffffffffff2b3746ffffff616e7fffffff616e7f495666ffffffffffff"
            + "412f4effffff7a6587ffffff7a6587614d6effffffffffff740006ffffffcf2c27fffffff9f9f91b1b1bf9f9f9c6c6c6"
            + "f9f9f9fffffff3f3f3e8e8e8ddddddd1d1d1111111e2e2e23636365252526d6d6d000000000000303030f1f1f19ecaff",
        // FruitSalad
        "003d41ffffff007980ffffff007980005e64ffffffffffff003d41ffffff16797fffffff16797f005e64ffffffffffff"
            + "003862ffffff46709effffff46709e2b5784ffffffffffff740006ffffffcf2c27fffffff8f9ff161c24f8f9ffc1c7d2"
            + "f8f9ffffffffeef4ffe3e8f4d7dde8ccd2dd0b1219d7e3f72b3746475364616e7f0000000000002b3139ebf1fd4dd9e3",
    ];

    // Blue, dark, medium contrast.
    public static readonly string[] BlueDarkMediumContrast =
    [
        // TonalSpot
        "c6deff0027466a94c4000000d1e4ffa0cafd001225003862d0ddf11a27358592a4000000d7e3f7bbc7db0512202b3746"
            + "edd3fb301e3c9f89ad000000f2daffd6bee41a0926412f4effd2cc540003ff5449000000111418e1e2e8111418111418"
            + "42454a05080b1b1e2225282d3033373b3e43ffffff43474ed9dce5aeb2ba8c9098000000000000e1e2e8272a2f1b4a76",
        // Fidelity
        "c6deff0027462196f3000000d1e4ff9ecaff001225003862c6deff0027467493b9000000d1e4ffa9c9f2001225153859"
            + "ffd4b43d1e00db7900000000ffdcc2ffb77b1f0c00552b00ffd2cc540003ff54490000000f1419dfe2ea0f14190f1419"
            + "41454b04080d1a1e2424282e2f33393a3e44ffffff404752d5ddeaabb2bf89919d000000000000dfe2ea262a30004a7f",
        // Monochrome
        "ffffff1b1b1bd4d4d4000000ababab919191000000000000dcdcdc1b1b1b919191000000c6c6c6ababab000000202020"
            + "e2e2e21b1b1b919191000000ababab919191000000000000ffd2cc540003ff5449000000131313e2e2e2131313131313"
            + "4444440707071d1d1d2828283232323e3e3effffff474747dcdcdcb2b2b2909090000000000000e2e2e22a2a2a484848",
        // Neutral
        "d5ddeb1e263189919e000000dbe3f1bfc7d509121b2f3742d9dce521262c8d9199000000dfe2ebc3c7cf0d111732363d"
            + "d0ddf11a27358592a4000000d7e3f7bbc7db0512202b3746ffd2cc540003ff5449000000131314e4e2e3131314131314"
            + "4444450707081d1d1f2828293232343d3d3fffffff474748dedcddb3b1b3919091000000000000e4e2e32a2a2b404954",
        // Vibrant
        "c6deff0027460095f6000000d1e4ff9ecaff001225003862d0dcff1825418490b2000000d9e2ffbac6ea03102c293653"
            + "d9d9ff1e214e8a8cc1000000e1e0ffc0c2fa080a392f3260ffd2cc540003ff54490000000d141cdde3ee0d141c0d141c"
            + "3f454e03080f181e262228312d333c383e47ffffff3f4753d5ddebaab2c089919e000000000000dde3ee242a33004a7f",
        // Expressive
        "c1e999142b00779b54000000c7ef9eacd285071400203e01ffcfea3a1b30af849d000000ffd8ede8b9d422071a4c2c41"
            + "d0dcff0e244e7d90c0000000d9e2ffb3c6f9000f3021355fffd2cc540003ff544900000011131ae1e2ec11131a11131a"
            + "42444c05070e1b1d2525282f30323a3b3d45ffffff424654d8dcecaeb1c18c909f000000000000e1e2ec272a31315012",
        // Content
        "c6deff0027462196f3000000d1e4ff9ecaff001225003862c6deff0027467493b9000000d1e4ffa9c9f2001225153859"
            + "f6d0ff42005ac073dd000000f9d8ffecb1ff2200315a0878ffd2cc540003ff54490000000f1419dfe2ea0f14190f1419"
            + "41454b04080d1a1e2424282e2f33393a3e44ffffff404752d5ddeaabb2bf89919d000000000000dfe2ea262a30004a7f",
        // Rainbow
        "c6deff0027465194da000000d1e4ff9ecaff001225003862d0ddf11a27358592a4000000d7e3f7bbc7db0512202b3746"
            + "edd3fb301e3c9f89ad000000f2daffd6bee41a0926412f4effd2cc540003ff5449000000131313e2e2e2131313131313"
            + "4444440707071d1d1d2828283232323e3e3effffff474747dcdcdcb2b2b2909090000000000000e2e2e22a2a2a004a7f",
        // FruitSalad
        "68effa002b2e00a0aa00000077f5ff4dd9e3001416003d4196eaf1002b2e479da40000009df0f780d4db001416003d41"
            + "c6deff0027466a94c4000000d1e4ffa0cafd001225003862ffd2cc540003ff54490000000d141cdde3ee0d141c0d141c"
            + "3f454e03080f181e262228312d333c383e47ffffff3b4858d0ddf1a6b3c68591a3000000000000dde3ee242a33005055",
    ];

    public static void AssertMatches(
        string[] schemes,
        DynamicSchemeVariant variant,
        ColorScheme colorScheme)
    {
        string colors = schemes[(int)variant];
        Assert.Equal(Roles.Length * 6, colors.Length);
        for (int i = 0; i < Roles.Length; i++)
        {
            string expected = $"{Roles[i].Name} ff{colors.Substring(i * 6, 6)}";
            Assert.Equal(expected, $"{Roles[i].Name} {Roles[i].Get(colorScheme).Value:x8}");
        }
    }
}
