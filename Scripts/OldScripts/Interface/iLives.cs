using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface iLives
{
    public void AddLife(int lifeAmount);
    public void RemoveLife(int lifeAmount);
    public int GetLives();
    public void Respawn();
}