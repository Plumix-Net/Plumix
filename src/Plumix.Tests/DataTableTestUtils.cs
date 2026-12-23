namespace Plumix.Tests;

// Dart parity source: material_ui/test/data_table_test_utils.dart (material_ui 1.11.1)

internal sealed record Dessert(
    string Name,
    int Calories,
    double Fat,
    int Carbs,
    double Protein,
    int Sodium,
    int Calcium,
    int Iron);

internal static class DataTableTestUtils
{
    public static readonly IReadOnlyList<Dessert> Desserts =
    [
        new("Frozen yogurt", 159, 6.0, 24, 4.0, 87, 14, 1),
        new("Ice cream sandwich", 237, 9.0, 37, 4.3, 129, 8, 1),
        new("Eclair", 262, 16.0, 24, 6.0, 337, 6, 7),
        new("Cupcake", 305, 3.7, 67, 4.3, 413, 3, 8),
        new("Gingerbread", 356, 16.0, 49, 3.9, 327, 7, 16),
        new("Jelly bean", 375, 0.0, 94, 0.0, 50, 0, 0),
        new("Lollipop", 392, 0.2, 98, 0.0, 38, 0, 2),
        new("Honeycomb", 408, 3.2, 87, 6.5, 562, 0, 45),
        new("Donut", 452, 25.0, 51, 4.9, 326, 2, 22),
        new("KitKat", 518, 26.0, 65, 7.0, 54, 12, 6),
    ];
}
