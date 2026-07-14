using System;

[Serializable]
public struct ShotResult
{
    public int x;
    public int y;
    
    // ID подбитого корабля. Если мимо, то будет -1
    public int shipId;    
    
    // Факт попадания (true — попал, false — мимо)
    public bool isHit;    
    
    // Уничтожен ли корабль целиком (сервер проверяет по остатку его палуб)
    public bool isSunk;   
    
    // Наступил ли конец игры (у одного из игроков кончились все 20 палуб)
    public bool isGameOver;
}