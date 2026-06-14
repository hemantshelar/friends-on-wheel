namespace FriendsOnWheel.Contracts.Dtos;

public class CountResultDto<T>
{
    public int Count { get; set; }

    public IReadOnlyList<T> Items { get; set; } = [];
}
