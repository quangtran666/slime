using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace MonoGameLibrary.Graphics;

public class TextureAtlas
{
    private Dictionary<string, TextureRegion> _regions;
    private Dictionary<string, Animation> _animations;
    public Texture2D Texture { get; set; }

    public TextureAtlas()
    {
        _regions = [];
        _animations = [];
    }

    public TextureAtlas(Texture2D texture)
        : this()
    {
        Texture = texture;
        _regions = [];
        _animations = [];
    }

    public void AddRegion(string name, int x, int y, int width, int height)
    {
        _regions[name] = new TextureRegion(Texture, x, y, width, height);
    }

    public TextureRegion GetRegion(string name)
    {
        return _regions[name];
    }

    public bool RemoveRegion(string name)
    {
        return _regions.Remove(name);
    }

    public void AddAnimation(string name, Animation animation)
    {
        _animations[name] = animation;
    }

    public Animation GetAnimation(string name)
    {
        return _animations[name];
    }

    public bool RemoveAnimation(string name)
    {
        return _animations.Remove(name);
    }

    public void Clear()
    {
        _regions.Clear();
    }

    public static TextureAtlas FromFile(ContentManager content, string fileName)
    {
        TextureAtlas atlas = new();
        string filePath = Path.Combine(content.RootDirectory, fileName);

        using Stream stream = TitleContainer.OpenStream(filePath);
        using XmlReader reader = XmlReader.Create(stream);
        XDocument doc = XDocument.Load(reader);
        XElement root = doc.Root;

        string texturePath = root.Element("Texture").Value;
        atlas.Texture = content.Load<Texture2D>(texturePath);

        var regions = root.Element("Regions")?.Elements("Region");
        if (regions is not null)
        {
            foreach (var region in regions)
            {
                string name = region.Attribute("name").Value;
                int x = int.Parse(region.Attribute("x").Value);
                int y = int.Parse(region.Attribute("y").Value);
                int width = int.Parse(region.Attribute("width").Value);
                int height = int.Parse(region.Attribute("height").Value);
                atlas.AddRegion(name, x, y, width, height);
            }
        }

        var animationElements = root.Element("Animations")?.Elements("Animation");
        if (animationElements is not null)
        {
            foreach (var animationElement in animationElements)
            {
                string name = animationElement.Attribute("name").Value;
                float delayInMilliseconds = float.Parse(
                    animationElement.Attribute("delay")?.Value ?? "0"
                );
                TimeSpan delay = TimeSpan.FromMilliseconds(delayInMilliseconds);
                List<TextureRegion> frames = [];
                var frameElements = animationElement.Elements("Frame");

                if (frameElements.Any())
                {
                    foreach (var frameElement in frameElements)
                    {
                        string regionName = frameElement.Attribute("region").Value;
                        TextureRegion region = atlas.GetRegion(regionName);
                        frames.Add(region);
                    }
                }

                Animation animation = new(frames, delay);
                atlas.AddAnimation(name, animation);
            }
        }

        return atlas;
    }

    public Sprite CreateSprite(string regionName)
    {
        TextureRegion region = GetRegion(regionName);
        return new Sprite(region);
    }

    public AnimatedSprite CreateAnimatedSprite(string animationName)
    {
        Animation animation = GetAnimation(animationName);
        return new AnimatedSprite(animation);
    }
}
