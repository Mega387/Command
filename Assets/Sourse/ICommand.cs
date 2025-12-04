using System.Collections;
using System.Collections.Generic;
using System.Windows.Input;
using UnityEngine;
using static System.Net.WebRequestMethods;

public interface ICommand
{
    void Invoke(Vector2 position);
    void Undo();
}