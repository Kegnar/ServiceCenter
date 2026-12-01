namespace ServiceCenter.WebApi.DTOs
{
    public class CreateRmaDto
    {
        public int? DeviceId { get; set; }
        public int CounterpartyId { get; set; }
        public int BroughtByPersonId { get; set; }
        public int AcceptedByEmployeeId { get; set; }
        public short RmaTypeId { get; set; }
        public bool IsFieldService { get; set; }
        public string? Comment { get; set; }

        //Для выездов
        public string? VisitAddress { get; set; }
        public int? TargetMasterId { get; set; }
        public DateTime? ScheduledAt { get; set; }

    }
}
