using System;
using System.Drawing;
using SDL;
using Silk.NET.OpenGL;
using Taiyaki.Windowing;

namespace Taiyaki;

public class Game
{
    public GameWindow Window { get; private set; }
    public GL Gl { get; private set; }
    
    public void Run()
    {
        if (!SDL3.SDL_Init(SDL_InitFlags.SDL_INIT_VIDEO))
        {
            throw new Exception("Failed to initialize SDL3");
        }
        
        SDL3.SDL_GL_SetAttribute(SDL_GLAttr.SDL_GL_CONTEXT_MAJOR_VERSION, 3);
        SDL3.SDL_GL_SetAttribute(SDL_GLAttr.SDL_GL_CONTEXT_MINOR_VERSION, 3);
        SDL3.SDL_GL_SetAttribute(SDL_GLAttr.SDL_GL_CONTEXT_PROFILE_MASK, 1);
        
        var windowConfig = new WindowInitConfig
        {
            Title = "game",
            Width = 1280,
            Height = 720,
            Resizable = true
        };
        
        Window = new GameWindow(windowConfig);
        Gl = GL.GetApi(Window.GlGetProcAddress);

        /*
        while (!Window.ShouldClose)
        {
            Update();
        }
        */
    }
    
    public void Update()
    {
        Window.ProcessEvents();
                    
        Gl.ClearColor(Color.Red);
        Gl.Clear((uint) ClearBufferMask.ColorBufferBit);
                    
        Window.SwapBuffers();
    }
}