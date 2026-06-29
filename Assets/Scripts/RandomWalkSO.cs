using UnityEngine;

[CreateAssetMenu(
    fileName = "SimpleRandomWalkParameters_",
    menuName = "PCG/Simple Random Walk Data"
)]
public class RandomWalkSO : ScriptableObject
{
    [Min(1)] public int iterations = 10;
    [Min(1)] public int walkLength = 10;
    public bool startRandomlyEachIteration = true;
}