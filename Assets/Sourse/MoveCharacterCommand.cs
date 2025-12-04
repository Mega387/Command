using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveCharacterCommand : ICommand
{
    private Transform _characterTransform;
    private Vector2 _prevPosition;
    private Vector2 _target;

    public MoveCharacterCommand(Transform character, Vector2 newPosition)
    {
        _characterTransform = character;
        if (_characterTransform != null)
        {
            _prevPosition = _characterTransform.position;
            _target = newPosition;

        }
    }

    public void Invoke(Vector2 position)
    {
        if (_characterTransform != null)
        {
            _prevPosition = _characterTransform.position;
            _target = position;
            _characterTransform.position = position;
            Debug.Log($"игрок переместился с {_prevPosition} на {position}");
        }
    }

    public void Undo()
    {
        if (_characterTransform != null)
        {

            Vector2 temp = _characterTransform.position;
            _characterTransform.position = _prevPosition;
            _prevPosition = temp;

            Debug.Log($"возвращен на {_characterTransform.position}");
        }
    }
}