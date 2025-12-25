using System.Collections.Generic;
using System.Drawing;
using SDL;
using Taiyaki.Windowing;

namespace Taiyaki.Input;

public unsafe class GameInput(GameWindow parent)
{
    public Point MousePosition
    {
        get
        {
            float* x = null;
            float* y = null;
            SDL3.SDL_GetMouseState(x, y);
            return new Point()
            {
                X = (int)(*x),
                Y = (int)(*y)
            };
        }
    }
    
    public void ProcessEvent(SDL_Event* sdlEvent)
    {
        if (sdlEvent->Type == SDL_EventType.SDL_EVENT_KEY_DOWN ||
            sdlEvent->Type == SDL_EventType.SDL_EVENT_KEY_UP)
        {
            var keyEvent = sdlEvent->key;
            _keyState[keyEvent.key] = sdlEvent->key.down;
        }
            
        if (sdlEvent->Type == SDL_EventType.SDL_EVENT_MOUSE_BUTTON_DOWN ||
            sdlEvent->Type == SDL_EventType.SDL_EVENT_MOUSE_BUTTON_UP)
        {
            var mouseEvent = sdlEvent->button;
            _mouseButtonState[mouseEvent.button] = mouseEvent.down;
        }
    }
    
    public bool IsKey(SDL_Keycode key)
    {
        return _keyState.ContainsKey(key) && _keyState[key];
    }
    
    public bool IsKeyDown(SDL_Keycode key)
    {
        return _keyState.ContainsKey(key) && _keyState[key];
    }
    
    private Dictionary<SDL_Keycode, bool> _keyState = new();
    private Dictionary<byte, bool> _mouseButtonState = new();
}