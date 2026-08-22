/// <summary>
/// Handles only monster image IDs that are proven to differ between the
/// Crystal wire protocol and Vortice's runtime monster-library slots.
/// All unlisted IDs remain unchanged.
/// </summary>
public static partial class CrystalMonsterProtocol
{
    public static Monster ReadImage(BinaryReader reader) => FromWireImage(reader.ReadUInt16());

    public static void WriteImage(BinaryWriter writer, Monster image) => writer.Write(ToWireImage(image));

    public static Monster FromWireImage(ushort value) =>
        SemanticByWire.TryGetValue(value, out var semantic) ? semantic : (Monster)value;

    public static ushort ToWireImage(Monster image) =>
        WireBySemantic.TryGetValue(image, out var wire) ? wire : (ushort)image;
}
