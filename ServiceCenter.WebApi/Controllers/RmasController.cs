using Microsoft.AspNetCore.Mvc;
using ServiceCenter.DAL;
using ServiceCenter.DAL.Models;
using ServiceCenter.DAL.Statuses;
using ServiceCenter.WebApi.DTOs;

namespace ServiceCenter.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RmasController : ControllerBase
    {
        private readonly RepairServiceContext _context;

        public RmasController(RepairServiceContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult> CreateRma([FromBody] CreateRmaDto dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var rma = new Rma
                {
                    DeviceId = dto.DeviceId,
                    CounterpartyId = dto.CounterpartyId,
                    BroughtByPersonId = dto.BroughtByPersonId,
                    AcceptedByEmployeeId = dto.AcceptedByEmployeeId,
                    MasterEmployeeId = dto.TargetMasterId ?? dto.AcceptedByEmployeeId,
                    RmaTypeId = dto.RmaTypeId,
                    StatusId = (short)RmaStatuses.DraftOrRequest,
                    IsFieldService = dto.IsFieldService,
                    Notice = dto.Comment,
                    CreatedAt = DateTime.UtcNow

                };
                _context.Rmas.Add(rma);
                await _context.SaveChangesAsync();

                var history = new RmaStatusHistory
                {
                    RmaId = rma.Id,
                    StatusId = rma.StatusId,
                    ChangedAt = DateTime.UtcNow,
                    ChangedByEmployeeId = dto.AcceptedByEmployeeId,
                    Comment = dto.Comment ?? "Успешно создано"
                };
                _context.RmaStatusHistories.Add(history);

                if (dto.IsFieldService)
                {
                    if (string.IsNullOrWhiteSpace(dto.VisitAddress))
                    {
                        return BadRequest("Для выездного ремонта необходимо указание адреса");
                    }

                    var visit = new RmaVisit
                    {
                        RmaId = rma.Id,
                        EmployeeId = dto.TargetMasterId ?? dto.AcceptedByEmployeeId,
                        ScheduledAt =
                            dto.ScheduledAt ??
                            DateTime.UtcNow.AddDays(1), // Если не выбрана дата, то планируем на завтра
                        VisitAddress = dto.VisitAddress,
                        StatusId = (short)VisitStatuses.Scheduled,

                    };
                    _context.RmaVisits.Add(visit);

                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return CreatedAtAction(nameof(CreateRma), new { id = rma.Id }, rma);
            }
            catch (Exception e)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, $"Критическая ошибка при создании ремонта");
            }
        }
    }

}
