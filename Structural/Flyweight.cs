namespace Structural
{
    interface ICharacterFlyweight
    {
        void Draw(int x, int y);
    }

    class CharacterGlyph : ICharacterFlyweight
    {
        private readonly char _symbol;
        private readonly string _fontFamily;
        private readonly int _fontSize;
        private readonly string _color;

        public CharacterGlyph(char symbol, string fontFamily, int fontSize, string color)
        {
            _symbol = symbol;
            _fontFamily = fontFamily;
            _fontSize = fontSize;
            _color = color;
        }

        public void Draw(int x, int y)
        {
            Console.WriteLine($"Drawing '{_symbol}' [Font: {_fontFamily}, Size: {_fontSize}, Color: {_color}] at ({x},{y})");
        }
    }

    class CharacterFlyweightFactory
    {
        private readonly Dictionary<(char, string, int, string), ICharacterFlyweight> flyweightMap = [];

        public ICharacterFlyweight GetFlyweight(char symbol, string fontFamily, int fontSize, string color)
        {
            var key = (symbol, fontFamily, fontSize, color);
            
            if (!flyweightMap.TryGetValue(key, out _))
            {
                ICharacterFlyweight? value = new CharacterGlyph(symbol, fontFamily, fontSize, color);
                flyweightMap.Add(key, value);
            }

            return flyweightMap[key];
        }

        public int GetFlyweightCount() => flyweightMap.Count;
    }

    class RenderedCharacter
    {
        private readonly ICharacterFlyweight _glyph;
        private readonly int _x, _y;

        public RenderedCharacter(ICharacterFlyweight glyph, int x, int y)
        {
            _glyph = glyph;
            _x = x;
            _y = y;
        }

        public void Render()
        {
            _glyph.Draw( _x, _y );
        }
    }

    class TextEditorClient
    {
        private readonly CharacterFlyweightFactory factory = new();
        private readonly List<RenderedCharacter> document = [];

        public void AddCharacter(char c, int x, int y, string font, int size, string color)
        {
            ICharacterFlyweight glyph = factory.GetFlyweight(c, font, size, color);
            document.Add(new RenderedCharacter(glyph, x, y));
        }

        public void RenderDocument()
        {
            foreach(RenderedCharacter rc in document)
            {
                rc.Render();
            }

            Console.WriteLine($"Total flyweight objects used: {factory.GetFlyweightCount()}");
        }
    }

    class Flyweight
    {
        static void Main()
        {
            TextEditorClient editor = new();

            // Render "Hello" with same style
            string word = "Hello";
            for (int i = 0; i < word.Length; i++)
            {
                editor.AddCharacter(word[i], 10 + i * 15, 50, "Arial", 14, "#000000");
            }

            // Render "World" with different font and color
            string word2 = "World";
            for (int i = 0; i < word2.Length; i++)
            {
                editor.AddCharacter(word2[i], 10 + i * 15, 100, "Times New Roman", 14, "#3333FF");
            }

            editor.RenderDocument();
        }
    }
}
