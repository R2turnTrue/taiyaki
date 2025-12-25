using System;

namespace Taiyaki;

class Program
{
    private static Game _game;
    
    static void Main(string[] args)
    {
        #if WASM
        try {
        #endif
            
            _game = new Game();
            _game.Run();
            
        #if WASM
        } catch (Exception e)
        {
            Console.Error.WriteLine($"Exception during game run: {e}");
        }
        #endif

        #if !WASM
        while (!_game.Window.ShouldClose)
        {
            Update();
        }
        #endif
    }
    
    static void Update()
    {
        _game.Update();
    }
}