using System;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using Microsoft.VisualBasic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace MonoGameLibrary.Graphics;

public class Tilemap
{
    private readonly Tileset _tileset;
    private readonly int[] _tiles;
    public int Rows { get; }
    public int Columns { get; }
    public int Count { get; }
    public Vector2 Scale { get; set; }
    public float TileWidth => _tileset.TileWidth * Scale.X;
    public float TileHeight => _tileset.TileHeight * Scale.Y;

    public Tilemap(Tileset tileset, int columns, int rows)
    {
        _tileset = tileset;
        Columns = columns;
        Rows = rows;
        Count = Columns * Rows;
        Scale = Vector2.One;
        _tiles = new int[Count];
    }

    public void SetTile(int index, int TilesetID)
    {
        _tiles[index] = TilesetID;
    }

    public void SetTile(int column, int row, int TilesetID)
    {
        int index = row * Columns + column;
        SetTile(index, TilesetID);
    }

    public TextureRegion GetTile(int index)
    {
        return _tileset.GetTile(_tiles[index]);
    }

    public TextureRegion GetTile(int column, int row)
    {
        int index = row * Columns + column;
        return GetTile(index);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        for (int i = 0; i < Count; i++)
        {
            int tilesetIndex = _tiles[i];
            TextureRegion tile = _tileset.GetTile(tilesetIndex);
            int column = i % Columns;
            int row = i / Columns;
            Vector2 position = new(column * TileWidth, row * TileHeight);
            tile.Draw(
                spriteBatch,
                position,
                Color.White,
                0.0f,
                Vector2.Zero,
                Scale,
                SpriteEffects.None,
                0.0f
            );
        }
    }

    public static Tilemap FromFile(ContentManager content, string filename)
    {
        string filePath = Path.Combine(content.RootDirectory, filename);
        using Stream stream = TitleContainer.OpenStream(filePath);
        using XmlReader reader = XmlReader.Create(stream);
        XDocument doc = XDocument.Load(reader);
        XElement root = doc.Root;

        XElement tilesetElement = root.Element("Tileset");
        // <Tileset region="0 0 100 100" tileWidth="10" tileHeight="10">contentPath</Tileset>
        string regionAttribute = tilesetElement.Attribute("region").Value;
        string[] split = regionAttribute.Split(" ", StringSplitOptions.RemoveEmptyEntries);
        int x = int.Parse(split.First());
        int y = int.Parse(split.Skip(1).First());
        int width = int.Parse(split.Skip(2).First());
        int height = int.Parse(split.Skip(3).First());

        int tileWidth = int.Parse(tilesetElement.Attribute("tileWidth").Value);
        int tileHeight = int.Parse(tilesetElement.Attribute("tileHeight").Value);
        string contentPath = tilesetElement.Value;

        Texture2D texture = content.Load<Texture2D>(contentPath);
        TextureRegion region = new(texture, x, y, width, height);
        Tileset tileset = new(region, tileWidth, tileHeight);

        // <Tiles>
        //      00 01 01 02
        //      03 04 04 05
        //      03 04 04 05
        //      06 07 07 08
        // </Tiles>
        XElement tilesElement = root.Element("Tiles");
        string[] rows = tilesElement
            .Value.Trim()
            .Split("\n", StringSplitOptions.RemoveEmptyEntries);
        int columnCount = rows.First().Split(" ", StringSplitOptions.RemoveEmptyEntries).Length;
        Tilemap tilemap = new(tileset, columnCount, rows.Length);

        for (int row = 0; row < rows.Length; row++)
        {
            string[] columns = rows[row].Trim().Split(" ", StringSplitOptions.RemoveEmptyEntries);
            for (int column = 0; column < columns.Length; column++)
            {
                int tilesetIndex = int.Parse(columns[column]);
                TextureRegion tile = tileset.GetTile(tilesetIndex);
                tilemap.SetTile(column, row, tilesetIndex);
            }
        }

        return tilemap;
    }
}
