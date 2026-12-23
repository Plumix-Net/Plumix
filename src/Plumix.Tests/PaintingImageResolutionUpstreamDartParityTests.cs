using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/painting/image_resolution_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class PaintingImageResolutionUpstreamDartParityTests : UpstreamDartTestBase
{
    private static void BuildAndTestWithOneAsset(string mainAssetPath)
    {
        Dictionary<string, List<Dictionary<object, object?>>> assetBundleMap =
            new Dictionary<string, List<Dictionary<object, object?>>>();

        var assetImage = new AssetImage(mainAssetPath, bundle: new TestAssetBundle(assetBundleMap));
        ImageConfiguration configuration = ImageConfiguration.Empty;

        assetImage.ObtainKey(configuration).AsTask().Then(ExpectAsync1<AssetBundleImageKey>(bundleKey =>
        {
            Assert.Equal(mainAssetPath, bundleKey.Name);
            Assert.Equal(1.0, bundleKey.Scale);
        }));
    }

    [Fact(DisplayName = "1.0 scale device tests When asset is main variant check scale is 1.0")]
    public void WhenAssetIsMainVariantCheckScaleIs10()
    {
        BuildAndTestWithOneAsset("assets/normalFolder/normalFile.png");
    }

    [Fact(DisplayName =
        "1.0 scale device tests When asset path and key are the same string even though it could be took as "
        + "a 3.0x variant")]
    public void WhenAssetPathAndKeyAreTheSameStringEvenThoughItCouldBeTookAsA30xVariant()
    {
        BuildAndTestWithOneAsset("assets/parentFolder/3.0x/normalFile.png");
    }

    [Fact(DisplayName =
        "1.0 scale device tests When asset path contains variant identifier as part of parent folder name "
        + "scale is 1.0")]
    public void WhenAssetPathContainsVariantIdentifierAsPartOfParentFolderNameScaleIs10()
    {
        BuildAndTestWithOneAsset("assets/parentFolder/__3.0x__/leafFolder/normalFile.png");
    }

    [Fact(DisplayName =
        "1.0 scale device tests When asset path contains variant identifier as part of leaf folder name scale is 1.0")]
    public void WhenAssetPathContainsVariantIdentifierAsPartOfLeafFolderNameScaleIs10()
    {
        BuildAndTestWithOneAsset("assets/parentFolder/__3.0x_leaf_folder_/normalFile.png");
    }

    [Fact(DisplayName =
        "1.0 scale device tests When asset path contains variant identifier as part of parent folder name "
        + "scale is 1.0")]
    public void T10ScaleDeviceTestsWhenAssetPathContainsVariantIdentifierAsPartOfParentFolderNam()
    {
        BuildAndTestWithOneAsset("assets/parentFolder/__3.0x__/leafFolder/normalFile.png");
    }

    [Fact(DisplayName =
        "1.0 scale device tests When asset path contains variant identifier in parent folder scale is 1.0")]
    public void WhenAssetPathContainsVariantIdentifierInParentFolderScaleIs10()
    {
        BuildAndTestWithOneAsset("assets/parentFolder/3.0x/leafFolder/normalFile.png");
    }

    [Fact(DisplayName = "High-res device behavior tests When asset is not main variant check scale is not 1.0")]
    public void WhenAssetIsNotMainVariantCheckScaleIsNot10()
    {
        const string mainAssetPath = "assets/normalFolder/normalFile.png";
        const string variantPath = "assets/normalFolder/3.0x/normalFile.png";

        Dictionary<string, List<Dictionary<object, object?>>> assetBundleMap =
            new Dictionary<string, List<Dictionary<object, object?>>>();

        Dictionary<object, object?> mainAssetVariantManifestEntry = new Dictionary<object, object?>();
        mainAssetVariantManifestEntry["asset"] = variantPath;
        mainAssetVariantManifestEntry["dpr"] = 3.0;
        assetBundleMap[mainAssetPath] = [mainAssetVariantManifestEntry];
        var testAssetBundle = new TestAssetBundle(assetBundleMap);

        var assetImage = new AssetImage(mainAssetPath, bundle: testAssetBundle);

        assetImage.ObtainKey(ImageConfiguration.Empty).AsTask().Then(ExpectAsync1<AssetBundleImageKey>(bundleKey =>
        {
            Assert.Equal(mainAssetPath, bundleKey.Name);
            Assert.Equal(1.0, bundleKey.Scale);
        }));

        assetImage.ObtainKey(new ImageConfiguration(Bundle: testAssetBundle, DevicePixelRatio: 3.0)).AsTask()
            .Then(ExpectAsync1<AssetBundleImageKey>(bundleKey =>
        {
            Assert.Equal(variantPath, bundleKey.Name);
            Assert.Equal(3.0, bundleKey.Scale);
        }));
    }

    [Fact(DisplayName =
        "High-res device behavior tests When high-res device and high-res asset not present in bundle then "
        + "return main variant")]
    public void WhenHighResDeviceAndHighResAssetNotPresentInBundleThenReturnMainVariant()
    {
        const string mainAssetPath = "assets/normalFolder/normalFile.png";

        Dictionary<string, List<Dictionary<object, object?>>> assetBundleMap =
            new Dictionary<string, List<Dictionary<object, object?>>>();

        assetBundleMap[mainAssetPath] = [];

        var testAssetBundle = new TestAssetBundle(assetBundleMap);

        var assetImage = new AssetImage(mainAssetPath, bundle: new TestAssetBundle(assetBundleMap));

        assetImage.ObtainKey(ImageConfiguration.Empty).AsTask().Then(ExpectAsync1<AssetBundleImageKey>(bundleKey =>
        {
            Assert.Equal(mainAssetPath, bundleKey.Name);
            Assert.Equal(1.0, bundleKey.Scale);
        }));

        assetImage.ObtainKey(new ImageConfiguration(Bundle: testAssetBundle, DevicePixelRatio: 3.0)).AsTask()
            .Then(ExpectAsync1<AssetBundleImageKey>(bundleKey =>
        {
            Assert.Equal(mainAssetPath, bundleKey.Name);
            Assert.Equal(1.0, bundleKey.Scale);
        }));
    }

    private const string MainAssetPath = "assets/normalFolder/normalFile.png";

    private const string VariantPath = "assets/normalFolder/3.0x/normalFile.png";

    private static void BuildBundleAndTestVariantLogic(
        double deviceRatio,
        double chosenAssetRatio,
        string expectedAssetPath)
    {
        Dictionary<string, List<Dictionary<object, object?>>> assetManifest =
            new Dictionary<string, List<Dictionary<object, object?>>>
        {
            ["assets/normalFolder/normalFile.png"] =
            [
                new Dictionary<object, object?>
                {
                    ["asset"] = "assets/normalFolder/normalFile.png",
                },
                new Dictionary<object, object?>
                {
                    ["asset"] = "assets/normalFolder/3.0x/normalFile.png",
                    ["dpr"] = 3.0,
                },
            ],
        };
        var testAssetBundle = new TestAssetBundle(assetManifest);

        var assetImage = new AssetImage(MainAssetPath, bundle: testAssetBundle);

        // we have 1.0 and 3.0, asking for 1.5 should give
        assetImage.ObtainKey(new ImageConfiguration(Bundle: testAssetBundle, DevicePixelRatio: deviceRatio)).AsTask()
            .Then(ExpectAsync1<AssetBundleImageKey>(bundleKey =>
        {
            Assert.Equal(expectedAssetPath, bundleKey.Name);
            Assert.Equal(chosenAssetRatio, bundleKey.Scale);
        }));
    }

    [Fact(DisplayName =
        "Regression - When assets available are 1.0 and 3.0 check devices with a range of scales Obvious "
        + "case 1.0 - we have exact asset")]
    public void ObviousCase10WeHaveExactAsset()
    {
        BuildBundleAndTestVariantLogic(1.0, 1.0, MainAssetPath);
    }

    [Fact(DisplayName =
        "Regression - When assets available are 1.0 and 3.0 check devices with a range of scales Obvious "
        + "case 3.0 - we have exact asset")]
    public void ObviousCase30WeHaveExactAsset()
    {
        BuildBundleAndTestVariantLogic(3.0, 3.0, VariantPath);
    }

    [Fact(DisplayName =
        "Regression - When assets available are 1.0 and 3.0 check devices with a range of scales Typical case 2.0")]
    public void TypicalCase20()
    {
        BuildBundleAndTestVariantLogic(2.0, 1.0, MainAssetPath);
    }

    [Fact(DisplayName =
        "Regression - When assets available are 1.0 and 3.0 check devices with a range of scales Borderline case 2.01")]
    public void BorderlineCase201()
    {
        BuildBundleAndTestVariantLogic(2.01, 3.0, VariantPath);
    }

    [Fact(DisplayName =
        "Regression - When assets available are 1.0 and 3.0 check devices with a range of scales Borderline case 2.9")]
    public void BorderlineCase29()
    {
        BuildBundleAndTestVariantLogic(2.9, 3.0, VariantPath);
    }

    [Fact(DisplayName =
        "Regression - When assets available are 1.0 and 3.0 check devices with a range of scales Typical case 4.0")]
    public void TypicalCase40()
    {
        BuildBundleAndTestVariantLogic(4.0, 3.0, VariantPath);
    }

    private sealed class TestAssetBundle : CachingAssetBundle
    {
        private readonly Dictionary<string, List<Dictionary<object, object?>>> _assetBundleMap;

        public Dictionary<string, int> LoadCallCount { get; set; } = new Dictionary<string, int>();

        public TestAssetBundle(Dictionary<string, List<Dictionary<object, object?>>> assetBundleMap)
        {
            _assetBundleMap = assetBundleMap;
        }

        public override Task<Stream> LoadAsync(string key, CancellationToken cancellationToken = default) =>
            Task.FromResult<Stream>(new MemoryStream(Load(key).ToUint8List()));

        private ByteData Load(string key)
        {
            if (key == "AssetManifest.bin")
            {
                return new StandardMessageCodec().EncodeMessage(_assetBundleMap)!;
            }

            LoadCallCount[key] = LoadCallCount.GetValueOrDefault(key) + 1;
            if (key == "one")
            {
                return DartMatchers.Also(
                    new ByteData(1),
                    it =>
                    {
                        it.SetUint8(0, 49);
                    });
            }
            throw new FlutterError("key not found");
        }

    }
}
