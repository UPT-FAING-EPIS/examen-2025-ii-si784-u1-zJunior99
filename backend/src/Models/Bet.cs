public class Bet
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int EventId { get; set; }
    public decimal Amount { get; set; }
    public DateTime BetDate { get; set; }
}