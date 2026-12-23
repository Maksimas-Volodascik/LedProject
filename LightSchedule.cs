
public class LightSchedule
{
    public TimeOnly OnAt { get; }
    public TimeOnly OffAt { get; }
    public LightSchedule(TimeOnly onAt, TimeOnly offAt)
    {
        OnAt = onAt;
        OffAt = offAt;
    }

    public bool IsOn(TimeOnly now)
    {
        if (OnAt == OffAt)
            return true;
 
        return now.IsBetween(OnAt, OffAt); 
    }
}
 