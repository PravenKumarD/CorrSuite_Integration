public class BodMessage<T> {
    public string Sender { get; set; }
    public string Facility { get; set; }
    public string SenderId { get; set; }
    public string PlantId { get; set; }
    public string SenderName { get; set; }
    public string BodId { get; set; }
    public string ReceiverId { get; set; }

    public T Data { get; set; }
}