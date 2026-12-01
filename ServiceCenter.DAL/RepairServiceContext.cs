using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ServiceCenter.DAL.Models;
using ServiceCenter.DAL.Statuses;

namespace ServiceCenter.DAL
{
    public class RepairServiceContext : DbContext
    {
        public DbSet<Account> Accounts { get; set; } = null!;
        public DbSet<Company> Companies { get; set; } = null!;
        public DbSet<CompanyRepresentative> CompanyRepresentatives { get; set; } = null!;
        public DbSet<Counterparty> Counterparties { get; set; } = null!;
        public DbSet<Device> Devices { get; set; } = null!;
        public DbSet<DeviceManufacturer> DeviceManufacturers { get; set; } = null!;
        public DbSet<DeviceType> DeviceTypes { get; set; } = null!;
        public DbSet<Employee> Employees { get; set; } = null!;
        public DbSet<GeneralLedger> GeneralLedger { get; set; } = null!;
        public DbSet<Item> Items { get; set; } = null!;
        public DbSet<ItemStatus> ItemStatuses { get; set; } = null!;
        public DbSet<MediaCategory> MediaCategories { get; set; } = null!;
        public DbSet<PaymentMethod> PaymentMethods { get; set; } = null!;
        public DbSet<PaymentPoint> PaymentPoints { get; set; } = null!;
        public DbSet<Person> Persons { get; set; } = null!;
        public DbSet<Position> Positions { get; set; } = null!;
        public DbSet<Rma> Rmas { get; set; } = null!;
        public DbSet<RmaStatus> RmaStatuses { get; set; } = null!;
        public DbSet<RmaItem> RmaItems { get; set; } = null!;
        public DbSet<RmaStatusHistory> RmaStatusHistories { get; set; } = null!;
        public DbSet<RmaType> RmaTypes { get; set; } = null!;
        public DbSet<RmaVisit> RmaVisits { get; set; } = null!;
        public DbSet<SerializedItem> SerializedItems { get; set; } = null!;
        public DbSet<StockOpt> StockOpts { get; set; } = null!;
        public DbSet<SupplyOrder> SupplyOrders { get; set; } = null!;
        public DbSet<SupplyOrderItem> SupplyOrderItems { get; set; } = null!;
        public DbSet<VisitStatus> VisitStatuses { get; set; } = null!;
        public DbSet<WarrantyTime> WarrantyTime { get; set; } = null!;

        public RepairServiceContext(DbContextOptions<RepairServiceContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var config = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .AddUserSecrets<RepairServiceContext>(optional: true)
                    .Build();

                var template = config.GetConnectionString("DefaultConnection") ??
                               throw new InvalidOperationException("Строка подключения не алло");

                var user = config["DbSecrets:User"] ?? string.Empty;
                var password = config["DbSecrets:Password"] ?? string.Empty;


                var connectionString = template
                    .Replace("{User}", user)
                    .Replace("{Password}", password);

                optionsBuilder.UseNpgsql(connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //1:1
            // Детали и услуги
            modelBuilder.Entity<Item>()
                .HasOne<StockOpt>()
                .WithOne(y => y.Item)
                .HasForeignKey<StockOpt>(y => y.ItemId)
                .OnDelete(DeleteBehavior.Cascade);

            #region Контрагенты

            // Контрагенты
            modelBuilder.Entity<Counterparty>
            (entity =>
            {
                entity.HasOne(x => x.Person)
                    .WithOne(y => y.Counterparty)
                    .HasForeignKey<Person>(y => y.CounterpartyId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.Company)
                    .WithOne(y => y.Counterparty)
                    .HasForeignKey<Company>(y => y.CounterpartyId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            //Представители контор
            modelBuilder.Entity<CompanyRepresentative>(entity =>
            {
                entity.HasKey(cr => new { cr.CompanyId, cr.PersonId });

                entity.HasOne(cr => cr.Company)
                    .WithMany()
                    .HasForeignKey(cr => cr.CompanyId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(cr => cr.Person)
                    .WithMany()
                    .HasForeignKey(cr => cr.PersonId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            #endregion

            // Сотрудники
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasOne(e => e.Position)
                    .WithMany()
                    .HasForeignKey(e => e.PositionId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasIndex(x => x.Login)
                    .IsUnique();

                entity.HasIndex(x => x.Phone)
                    .IsUnique();
            });

            //Сроки гарантии
            modelBuilder.Entity<WarrantyTime>(entity =>
            {
                entity.HasKey(c => new { c.TypeId, c.ManufacturerId });

                entity.HasOne(c => c.DeviceType)
                    .WithMany()
                    .HasForeignKey(c => c.TypeId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(c => c.DeviceManufacturer)
                    .WithMany()
                    .HasForeignKey(c => c.ManufacturerId)
                    .OnDelete(DeleteBehavior.Cascade);
            });


            #region Ремонты

            //Ремонты
            modelBuilder.Entity<Rma>(entity =>
            {
                //Устройство
                entity.HasOne(d => d.Device)
                    .WithMany()
                    .HasForeignKey(r => r.DeviceId)
                    .OnDelete(DeleteBehavior.Restrict);

                //Контрагент
                entity.HasOne(c => c.Counterparty)
                    .WithMany()
                    .HasForeignKey(c => c.CounterpartyId)
                    .OnDelete(DeleteBehavior.Restrict);

                //Контакт
                entity.HasOne(p => p.Person)
                    .WithMany()
                    .HasForeignKey(p => p.BroughtByPersonId)
                    .OnDelete(DeleteBehavior.Restrict);

                //Приемщик
                entity.HasOne(e => e.AcceptedByEmployee)
                    .WithMany()
                    .HasForeignKey(a => a.AcceptedByEmployeeId)
                    .OnDelete(DeleteBehavior.Restrict);

                //Текущий инженер
                entity.HasOne(m => m.MasterEmployee)
                    .WithMany()
                    .HasForeignKey(m => m.MasterEmployeeId)
                    .OnDelete(DeleteBehavior.Restrict);

                //Статус ремонта
                entity.HasOne(s => s.RmaStatus)
                    .WithMany()
                    .HasForeignKey(s => s.StatusId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Фото-видео материалы
            modelBuilder.Entity<RmaMedia>(entity =>
            {
                entity.HasOne(m => m.MediaCategory)
                    .WithMany()
                    .HasForeignKey(m => m.MediaCategoryId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(m => m.Rma)
                    .WithMany()
                    .HasForeignKey(m => m.RmaId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(m => m.AddedByEmployee)
                    .WithMany()
                    .HasForeignKey(m => m.AddedByEmployeeId).
                    OnDelete(DeleteBehavior.Restrict);

                entity.ToTable(t => t.HasCheckConstraint("CK_RmaMedia_FileSizeBytes", "file_size_bytes > 0"));
            });

            #endregion

            //План счетов

            modelBuilder.Entity<Account>(entity =>
            {
                entity.HasIndex(a => a.Name).IsUnique();

                entity.HasOne(a => a.ParentAccount)
                    .WithMany(p => p.SubAccounts)
                    .HasForeignKey(a => a.ParentId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            #region Книга учета

            //Книга учета
            modelBuilder.Entity<GeneralLedger>(entity =>
            {
                //Дебет
                entity.HasOne(d => d.DebitAccount)
                    .WithMany()
                    .HasForeignKey(d => d.DebitAccountId)
                    .OnDelete(DeleteBehavior.Restrict);

                //Кредит
                entity.HasOne(c => c.CreditAccount)
                    .WithMany()
                    .HasForeignKey(c => c.CreditAccountId)
                    .OnDelete(DeleteBehavior.Restrict);

                //Пункт оплаты (Филиал)
                entity.HasOne(p => p.PaymentPoint)
                    .WithMany()
                    .HasForeignKey(p => p.PaymentPointId)
                    .OnDelete(DeleteBehavior.Restrict);

                //Тип оплаты
                entity.HasOne(p => p.PaymentMethod)
                    .WithMany()
                    .HasForeignKey(p => p.PaymentMethodId)
                    .OnDelete(DeleteBehavior.Restrict);

                //Кто взял денег
                entity.HasOne(e => e.Employee)
                    .WithMany()
                    .HasForeignKey(e => e.EmployeeId)
                    .OnDelete(DeleteBehavior.Restrict);

                //От кого взяли денег
                entity.HasOne(c => c.Counterparty)
                    .WithMany()
                    .HasForeignKey(c => c.CounterpartyId)
                    .OnDelete(DeleteBehavior.Restrict);

                //Под какой ремонт
                entity.HasOne(r => r.Rma)
                    .WithMany()
                    .HasForeignKey(r => r.RmaId)
                    .OnDelete(DeleteBehavior.SetNull);

                //Индексы

                entity.HasOne(gl => gl.DebitAccount)
                    .WithMany().HasForeignKey(gl => gl.DebitAccountId).OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(gl => gl.CreditAccount)
                    .WithMany()
                    .HasForeignKey(gl => gl.CreditAccountId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            #endregion

            //SEED DATA

            #region Типы и статусы ремонтов

            // Типы ремонтов
            modelBuilder.Entity<RmaType>().HasData(
                new RmaType { Id = 1, Name = "Платный" },
                new RmaType { Id = 2, Name = "Гарантийный" },
                new RmaType { Id = 3, Name = "Повторный (Гарантия СЦ)" },
                new RmaType { Id = 4, Name = "Страховой / Корпоративный" },
                new RmaType { Id = 5, Name = "Диагностика" }
            );

            //Статусы ремонта
            modelBuilder.Entity<RmaStatus>()
                .HasData(
                new RmaStatus { Id = (short)Statuses.RmaStatuses.DraftOrRequest, Name = "Запрос" },
                new RmaStatus { Id = (short)Statuses.RmaStatuses.Accepted, Name = "Прием" },
                new RmaStatus { Id = (short)Statuses.RmaStatuses.Diagnostics, Name = "Диагностика" },
                new RmaStatus { Id = (short)Statuses.RmaStatuses.Repairing, Name = "Ремонт" },
                new RmaStatus { Id = (short)Statuses.RmaStatuses.Ready, Name = "Готов" },
                new RmaStatus { Id = (short)Statuses.RmaStatuses.Ship, Name = "Выдан" },
                new RmaStatus { Id = (short)Statuses.RmaStatuses.Closed, Name = "Закрыт" }
            );

            // Статус деталей с серийником
            modelBuilder.Entity<ItemStatus>()
                .HasData(
                new ItemStatus { Id = (short)Statuses.ItemStatuses.InStock, Name = "На складе" },
                new ItemStatus { Id = (short)Statuses.ItemStatuses.Reserved, Name = "В резерве" },
                new ItemStatus { Id = (short)Statuses.ItemStatuses.SoldOrInstalled, Name = "Продано/Установлено" },
                new ItemStatus { Id = (short)Statuses.ItemStatuses.SupplierRepair, Name = "В ремонте у поставщика" },
                new ItemStatus { Id = (short)Statuses.ItemStatuses.LostOrWrittenOf, Name = "Утеряно/Списано" }
            );

            modelBuilder.Entity<VisitStatus>()
                .HasData(
                    new VisitStatus { Id = (short)Statuses.VisitStatuses.Scheduled, Name = "Согласован" },
                    new VisitStatus { Id = (short)Statuses.VisitStatuses.InTransit, Name = "В пути" },
                    new VisitStatus { Id = (short)Statuses.VisitStatuses.OnSite, Name = "На объекте" },
                    new VisitStatus { Id = (short)Statuses.VisitStatuses.Completed, Name = "Выполнен успешно" },
                    new VisitStatus { Id = (short)Statuses.VisitStatuses.Canceled, Name = "Отменен клиентом" },
                    new VisitStatus { Id = (short)Statuses.VisitStatuses.Failed, Name = "Отменен по другим причинам" }
            );
            #endregion

            #region Способы оплаты

            modelBuilder.Entity<PaymentMethod>().HasData(
                new PaymentMethod { Id = 1, Name = "Наличные" },
                new PaymentMethod { Id = 2, Name = "Банковский терминал (карта)" },
                new PaymentMethod { Id = 3, Name = "Система быстрых платежей" },
                new PaymentMethod { Id = 4, Name = "Оплата по реквизитам" }
            );

            modelBuilder.Entity<MediaCategory>().HasData(
                new MediaCategory { Id = 1, Name = "Дефект" },
                new MediaCategory { Id = 2, Name = "Неисправный компонент" },
                new MediaCategory { Id = 3, Name = "Документы о покупке" },
                new MediaCategory { Id = 4, Name = "Серийный номер" },
                new MediaCategory { Id = 5, Name = "Акт" },
                new MediaCategory { Id = 6, Name = "Прочее" }
            );
            #endregion

            #region План счетов

            modelBuilder.Entity<Account>().HasData(
                // Внеоборотные активы
                new Account { Id = "01", Name = "Основные средства", ParentId = null },
                new Account { Id = "02", Name = "Амортизация основных средств", ParentId = null },

                // Производственные запасы
                new Account { Id = "10", Name = "Материалы и запчасти для ремонтов", ParentId = null },
                new Account { Id = "10.1", Name = "Запчасти на основном складе", ParentId = "10" },
                new Account { Id = "10.2", Name = "Запчасти, выданные под отчет", ParentId = "10" },

                //Затраты на производство
                new Account { Id = "26", Name = "Общехозяйственные расходы", ParentId = null },

                //Готовая продукция и товары
                new Account { Id = "40", Name = "Выпуск продукции (работ, услуг)", ParentId = null },
                new Account { Id = "41", Name = "Товары", ParentId = null },
                new Account { Id = "41.1", Name = "Товары на складах", ParentId = "41" },
                new Account { Id = "41.1.1", Name = "Основной склад", ParentId = "41.1" },
                new Account { Id = "41.1.2", Name = "Витрина", ParentId = "41.1" },
                new Account
                {
                    Id = "41.2",
                    Name = "Товары в движении",
                    ParentId = "41"
                }, // резерв для клиента или не проведенное перемещение между складами

                //Денежные средства
                new Account { Id = "50", Name = "Касса", ParentId = null },
                new Account { Id = "51", Name = "Расчетные счета", ParentId = null },
                new Account { Id = "57", Name = "Переводы в пути", ParentId = null },

                //Расчеты
                new Account { Id = "60", Name = "Расчеты с поставщиками и подрядчиками", ParentId = null },
                new Account { Id = "62", Name = "Расчеты с покупателями и заказчиками", ParentId = null },
                new Account { Id = "68", Name = "Расчеты по налогам и сборам", ParentId = null },
                new Account { Id = "69", Name = "Расчеты по социальному страхованию и обеспечению", ParentId = null },
                new Account { Id = "69.1", Name = "Расчеты по социальному страхованию", ParentId = "69" },
                new Account { Id = "69.2", Name = "Расчеты по пенсионному страхованию", ParentId = "69" },
                new Account
                {
                    Id = "69.3",
                    Name = "Расчеты по обязательному медицинскому страхованию",
                    ParentId = "69"
                },
                new Account { Id = "70", Name = "Расчеты с персоналом по оплате труда", ParentId = null },
                new Account { Id = "71", Name = "Расчеты с подотчетными лицами", ParentId = null },
                new Account { Id = "73", Name = "Расчеты с персоналом по прочим операциям", ParentId = null },
                new Account { Id = "73.1", Name = "Расчеты по предоставленным займам", ParentId = "73" },
                new Account { Id = "73.2", Name = "Расчеты по возмещению материального ущерба", ParentId = "73" },

                //Капитал
                new Account { Id = "80", Name = "Уставный капитал", ParentId = null },

                //Финансовые результаты
                new Account { Id = "90", Name = "Продажи", ParentId = null },
                new Account { Id = "90.1", Name = "Выручка", ParentId = "90" },
                new Account { Id = "90.2", Name = "Себестоимость продаж", ParentId = "90" },
                new Account { Id = "90.3", Name = "НДС", ParentId = "90" },
                new Account { Id = "90.4", Name = "Акцизы", ParentId = "90" },
                new Account { Id = "90.9", Name = "Прибыль/убыток от продаж", ParentId = "90" },
                new Account { Id = "91", Name = "Прочие доходы и расходы", ParentId = null },
                new Account { Id = "91.1", Name = "Прочие доходы", ParentId = "91" },
                new Account { Id = "91.2", Name = "Прочие расходы", ParentId = "91" },
                new Account { Id = "91.9", Name = "Сальдо прочих доходов и расходов", ParentId = "91" },
                new Account { Id = "94", Name = "Недостачи и потери от порчи ценностей", ParentId = null },
                new Account { Id = "96", Name = "Резервы предстоящих расходов", ParentId = null },
                new Account { Id = "99", Name = "Прибыли и убытки", ParentId = null }
            );

            #endregion

        }
    }
}