using System;
using SDL;
using Taiyaki.Input;

namespace Taiyaki.Windowing;

public unsafe class GameWindow : IDisposable
{
    public SDL_Window* WindowHandle { get; private set; }
    public SDL_GLContextState* ContextHandle { get; private set; }
    
    public bool ShouldClose { get; set; } = false;
    
    public GameInput Input { get; }
    
    public GameWindow(WindowInitConfig config)
    {
        Input = new GameInput(this);
        WindowHandle = SDL3.SDL_CreateWindow(config.Title, config.Width, config.Height, SDL_WindowFlags.SDL_WINDOW_OPENGL);
        if (WindowHandle == null)
        {
            throw new Exception("Failed to create SDL3 window: " + SDL3.SDL_GetError());
        }
    
        ContextHandle = SDL3.SDL_GL_CreateContext(WindowHandle);
        if (ContextHandle == null)
        {
            throw new Exception("Failed to create OpenGL context: " + SDL3.SDL_GetError());
        }
    }
    
    public void ProcessEvents()
    {
        SDL_Event* sdlEvent = stackalloc SDL_Event[1];
        while (SDL3.SDL_PollEvent(sdlEvent))
        {
            if (sdlEvent->Type == SDL_EventType.SDL_EVENT_QUIT)
            {
                ShouldClose = true;
            }
            
            Input.ProcessEvent(sdlEvent);
        }
    }

    public nint GlGetProcAddress(string proc)
    {
        return SDL3.SDL_GL_GetProcAddress(proc);
    }
    
    public void SwapBuffers()
    {
        SDL3.SDL_GL_SwapWindow(WindowHandle);
    }

    public void Dispose()
    {
        SDL3.SDL_GL_DestroyContext(ContextHandle);
        SDL3.SDL_DestroyWindow(WindowHandle);
    }
}