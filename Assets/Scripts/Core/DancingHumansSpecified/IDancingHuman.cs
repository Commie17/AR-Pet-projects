public interface IDancingHuman
{
    public void SetDanceType(HumansTypes humansType);
    public HumansTypes GetDanceType();
    
    public void SetSpeed(float speed);
    public float GetSpeed();
    
    public float GetEnergy();
}
