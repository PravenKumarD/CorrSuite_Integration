using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.infrastructure.ctidbrepo;
using corr.integration.intg.entity;
using Moq;

namespace corr.integration.core.handler.Tests
{
    public class MachineExportDataHandlerTests
    {
        private readonly Mock<IMachineDao> _machineDaoMock;
        private readonly Mock<IMachineRepo> _machineRepoMock;
        private readonly MachineExportDataHandler _handler;

        public MachineExportDataHandlerTests()
        {
            _machineDaoMock = new Mock<IMachineDao>();
            _machineRepoMock = new Mock<IMachineRepo>();
            _handler = new MachineExportDataHandler(_machineDaoMock.Object, _machineRepoMock.Object);
        }

        [Fact]
        public async Task GetDataForExport_ReturnsMachines()
        {
            // Arrange
            var eventListener = new EventListenerDto
            {
                BatchSize = 10,
                EventListenerConfig = new EventListenerConfigDto { Data = "SELECT * FROM Machines" }
            };

            var eventStatus = new EventListenerStatusDto();
            var transaction = new ExportTransactionDto();

            var expectedData = new List<ExportData<MachineDto>>
                {
                new ExportData<MachineDto>
                {
                    Data = new MachineDto
                    {
                        PlantId = "Plant001",
                        Defconfig = "SampleDefConfig",
                        MachineDescription = "Sample Machine Description",
                        MachineID = "Machine001",
                        IsActive = true,
                        AreaLink = 1,
                        MachineType = 2,
                        CombinationsSupported = 3,
                        MaxPullAhead = 4,
                        MinBacklog = 5.5,
                        MaxBacklog = 6.6,
                        MaxColors = 7,
                        SetupAdjustment = 8,
                        RunningAdjustment = 9,
                        RequestedStatus = 10,
                        MachineStatus = 11,
                        MachineScheduled = 12,
                        MachineConfig = 13,
                        MaxIdleTime = 14,
                        OverbookSlack = 15,
                        LinkStatus = 16,
                        RunningRateLength = 17.7,
                        RunningRateCount = 18,
                        AverageRunningSpeed = 19,
                        MaximumSetupDuration = "20m",
                        MaxKicks = 21,
                        BottleneckLimit = 22,
                        StationdryLimit = 23,
                        StationClass = 24,
                        Conveyorized = 25,
                        LateSlackLimit = 26,
                        SpokenClass = "ClassA",
                        StationClassDescription = "Station Class Desc",
                        ConfigurationTimestamp = DateTime.UtcNow,
                        DateTimeLastChange = DateTime.UtcNow,
                        DischargeDirection = 27,
                        DownTimeReasonDefault = 28,
                        WasteReasonDefault = 29,
                        MaxStackHeight = 30.3,
                        AutoComplete = 31,
                        AverageWidth = 32.2,
                        IsSlitter = 33,
                        RAOActive = 34,
                        DataInt2302 = 35,
                        PostDelay = 36,
                        RestrictedFeedBackFlag = 37,
                        UseDefProductionTimes = 38,
                        CorrugatorPrefDateAdjustment = 39,
                        HostMachineCode = "HostCode001",
                        TagsNotPrintedFlag = 40,
                        ScheduleExportFlag = 41,
                        ReceivingMachineCompletionDelay = 42,
                        AutomaticLockRegion = 43.4,
                        DeletedFlag = 44,
                        ArchiveFlag = 45,
                        TargetrunSpeed = 46.5,
                        TargetFeedsPerOpenHour = 47,
                        ReceivingMachineFlag = 48,
                        DefWasteReasonLink = 49,
                        PhantomMachineLink = 50,
                        PlantLink = 51,
                        TargetFeedsPerAvailHour = 48,
                        TargetFeedsPerRunHour = 49,
                        TargetFeedsPerSetRunHour = 50,
                        TargetAreaPerOpenHour = 51.1,
                        TargetAreaPerAvailHour = 52.2,
                        TargetAreaPerRunHour = 53.3,
                        TargetAreaPerSetRunHour = 54.4,
                        DefaultTargetSetupDuration = 57,
                        DefaultScheduleStartHour = 58,
                        DefaultScheduleDuration = 59,
                        TargetSetupDurationCoefficient = 60.5,
                        DefaultTargetRunRate = 61.6,
                        BPDefaultRevenuePerHour = 62.7,
                        BPAreaPerHour = 63.8,
                        BaseSetupWasteFeeds = 64,
                        CostRolloverDate = DateTime.UtcNow
                    }
                }
            };

            _machineDaoMock.Setup(x => x.GetAllMachines(It.IsAny<string>()))
                .ReturnsAsync(expectedData);

            // Act
            var result = await _handler.GetDataForExport(eventListener, eventStatus, transaction);

            // Assert
            Assert.Single(result);
            var machine = result.First().Data;
            Assert.Equal("Plant001", machine.PlantId);
            Assert.Equal("SampleDefConfig", machine.Defconfig);
            Assert.Equal("Sample Machine Description", machine.MachineDescription);
            Assert.Equal(1, machine.AreaLink);
            Assert.Equal((short)2, machine.MachineType);
            Assert.Equal((short)3, machine.CombinationsSupported);
            Assert.Equal(4, machine.MaxPullAhead);
            Assert.Equal(5.5, machine.MinBacklog);
            Assert.Equal(6.6, machine.MaxBacklog);
            Assert.Equal((short)7, machine.MaxColors);
            Assert.Equal((short)8, machine.SetupAdjustment);
            Assert.Equal((short)9, machine.RunningAdjustment);
            Assert.Equal((short)10, machine.RequestedStatus);
            Assert.Equal((short)11, machine.MachineStatus);
            Assert.Equal(12, machine.MachineScheduled.Value);
            Assert.Equal(13, machine.MachineConfig.Value);
            Assert.Equal((short)14, machine.MaxIdleTime);
            Assert.Equal(15, machine.OverbookSlack.Value);
            Assert.Equal(16, machine.LinkStatus.Value);
            Assert.Equal(17.7, machine.RunningRateLength);
            Assert.Equal((short)18, machine.RunningRateCount);
            Assert.Equal(19, machine.AverageRunningSpeed);
            Assert.Equal("20m", machine.MaximumSetupDuration);
            Assert.Equal(21, machine.MaxKicks);
            Assert.Equal(22, machine.BottleneckLimit);
            Assert.Equal(23, machine.StationdryLimit);
            Assert.Equal((short)24, machine.StationClass);
            Assert.Equal(25, machine.Conveyorized.Value);
            Assert.Equal((short)26, machine.LateSlackLimit);
            Assert.Equal("ClassA", machine.SpokenClass);
            Assert.Equal("Station Class Desc", machine.StationClassDescription);
            Assert.Equal(expectedData.First().Data.ConfigurationTimestamp, machine.ConfigurationTimestamp);
            Assert.Equal(expectedData.First().Data.DateTimeLastChange, machine.DateTimeLastChange);
            Assert.Equal(27, machine.DischargeDirection.Value);
            Assert.Equal(28, machine.DownTimeReasonDefault);
            Assert.Equal(29, machine.WasteReasonDefault);
            Assert.Equal(30.3, machine.MaxStackHeight);
            Assert.Equal(31, machine.AutoComplete.Value);
            Assert.Equal(32.2, machine.AverageWidth);
            Assert.Equal(33, machine.IsSlitter.Value);
            Assert.Equal(34, machine.RAOActive.Value);
            Assert.Equal(35, machine.DataInt2302);
            Assert.Equal(36, machine.PostDelay);
            Assert.Equal(37, machine.RestrictedFeedBackFlag);
            Assert.Equal(38, machine.UseDefProductionTimes);
            Assert.Equal(39, machine.CorrugatorPrefDateAdjustment);
            Assert.Equal("HostCode001", machine.HostMachineCode);
            Assert.Equal(40, machine.TagsNotPrintedFlag);
            Assert.Equal(41, machine.ScheduleExportFlag);
            Assert.Equal(42, machine.ReceivingMachineCompletionDelay);
            Assert.Equal(43.4, machine.AutomaticLockRegion);
            Assert.Equal(44, machine.DeletedFlag);
            Assert.Equal(45, machine.ArchiveFlag);
            Assert.Equal(46.5, machine.TargetrunSpeed);
            Assert.Equal(47, machine.TargetFeedsPerOpenHour);
            Assert.Equal(48, machine.ReceivingMachineFlag);
            Assert.Equal(49, machine.DefWasteReasonLink);
            Assert.Equal(50, machine.PhantomMachineLink);
            Assert.Equal(51, machine.PlantLink);
            Assert.Equal(48, machine.TargetFeedsPerAvailHour);
            Assert.Equal(49, machine.TargetFeedsPerRunHour);
            Assert.Equal(50, machine.TargetFeedsPerSetRunHour);
            Assert.Equal(51.1, machine.TargetAreaPerOpenHour);
            Assert.Equal(52.2, machine.TargetAreaPerAvailHour);
            Assert.Equal(53.3, machine.TargetAreaPerRunHour);
            Assert.Equal(54.4, machine.TargetAreaPerSetRunHour);
            Assert.Equal(57, machine.DefaultTargetSetupDuration);
            Assert.Equal(58, machine.DefaultScheduleStartHour);
            Assert.Equal(59, machine.DefaultScheduleDuration);
            Assert.Equal(60.5, machine.TargetSetupDurationCoefficient);
            Assert.Equal(61.6, machine.DefaultTargetRunRate);
            Assert.Equal(62.7, machine.BPDefaultRevenuePerHour);
            Assert.Equal(63.8, machine.BPAreaPerHour);
            Assert.Equal(64, machine.BaseSetupWasteFeeds);
            Assert.Equal(expectedData.First().Data.CostRolloverDate, machine.CostRolloverDate);
            Assert.Equal("Machine001", machine.MachineID);
            Assert.Equal(true, machine.IsActive);
            _machineDaoMock.Verify(
                x => x.GetAllMachines(It.Is<string>(q => q.Contains("OFFSET 0 ROWS FETCH NEXT 10 ROWS ONLY"))),
                Times.Once);
        }

        [Fact]
        public async Task GetBulkDataForExport_UsesOffsetAndReturnsMachines()
        {
            // Arrange
            var eventListener = new EventListenerDto
            {
                BatchSize = 5,
                EventListenerConfig = new EventListenerConfigDto { Data = "SELECT * FROM Machines" }
            };

            var eventStatus = new EventListenerStatusDto { Pointer = 15 };
            var transaction = new ExportTransactionDto();

            var expectedData = new List<ExportData<MachineDto>>
                {
                    new ExportData<MachineDto>
                    {
                        Data = new MachineDto
                        {
                            PlantId = "Plant001",
                            Defconfig = "SampleDefConfig",
                            MachineDescription = "Sample Machine Description",
                            MachineID = "BulkMachine001",
                            IsActive = true,
                            AreaLink = 1,
                            MachineType = 2,
                            CombinationsSupported = 3,
                            MaxPullAhead = 4,
                            MinBacklog = 5.5,
                            MaxBacklog = 6.6,
                            MaxColors = 7,
                            SetupAdjustment = 8,
                            RunningAdjustment = 9,
                            RequestedStatus = 10,
                            MachineStatus = 11,
                            MachineScheduled = 12,
                            MachineConfig = 13,
                            MaxIdleTime = 14,
                            OverbookSlack = 15,
                            LinkStatus = 16,
                            RunningRateLength = 17.7,
                            RunningRateCount = 18,
                            AverageRunningSpeed = 19,
                            MaximumSetupDuration = "20m",
                            MaxKicks = 21,
                            BottleneckLimit = 22,
                            StationdryLimit = 23,
                            StationClass = 24,
                            Conveyorized = 25,
                            LateSlackLimit = 26,
                            SpokenClass = "ClassA",
                            StationClassDescription = "Station Class Desc",
                            ConfigurationTimestamp = DateTime.UtcNow,
                            DateTimeLastChange = DateTime.UtcNow,
                            DischargeDirection = 27,
                            DownTimeReasonDefault = 28,
                            WasteReasonDefault = 29,
                            MaxStackHeight = 30.3,
                            AutoComplete = 31,
                            AverageWidth = 32.2,
                            IsSlitter = 33,
                            RAOActive = 34,
                            DataInt2302 = 35,
                            PostDelay = 36,
                            RestrictedFeedBackFlag = 37,
                            UseDefProductionTimes = 38,
                            CorrugatorPrefDateAdjustment = 39,
                            HostMachineCode = "HostCode001",
                            TagsNotPrintedFlag = 40,
                            ScheduleExportFlag = 41,
                            ReceivingMachineCompletionDelay = 42,
                            AutomaticLockRegion = 43.4,
                            DeletedFlag = 44,
                            ArchiveFlag = 45,
                            TargetrunSpeed = 46.5,
                            TargetFeedsPerOpenHour = 47,
                            ReceivingMachineFlag = 48,
                            DefWasteReasonLink = 49,
                            PhantomMachineLink = 50,
                            PlantLink = 51,
                            TargetFeedsPerAvailHour = 48,
                            TargetFeedsPerRunHour = 49,
                            TargetFeedsPerSetRunHour = 50,
                            TargetAreaPerOpenHour = 51.1,
                            TargetAreaPerAvailHour = 52.2,
                            TargetAreaPerRunHour = 53.3,
                            TargetAreaPerSetRunHour = 54.4,
                            DefaultTargetSetupDuration = 57,
                            DefaultScheduleStartHour = 58,
                            DefaultScheduleDuration = 59,
                            TargetSetupDurationCoefficient = 60.5,
                            DefaultTargetRunRate = 61.6,
                            BPDefaultRevenuePerHour = 62.7,
                            BPAreaPerHour = 63.8,
                            BaseSetupWasteFeeds = 64,
                            CostRolloverDate = DateTime.UtcNow
                    }
                    }
                };

            _machineDaoMock.Setup(x => x.GetAllMachines(It.IsAny<string>()))
                .ReturnsAsync(expectedData);

            // Act
            var result = await _handler.GetBulkDataForExport(eventListener, eventStatus, transaction);

            // Assert
            Assert.Single(result);
            var machine = result.First().Data;
            Assert.Equal("Plant001", machine.PlantId);
            Assert.Equal("SampleDefConfig", machine.Defconfig);
            Assert.Equal("Sample Machine Description", machine.MachineDescription);
            Assert.Equal(1, machine.AreaLink);
            Assert.Equal((short)2, machine.MachineType);
            Assert.Equal((short)3, machine.CombinationsSupported);
            Assert.Equal(4, machine.MaxPullAhead);
            Assert.Equal(5.5, machine.MinBacklog);
            Assert.Equal(6.6, machine.MaxBacklog);
            Assert.Equal((short)7, machine.MaxColors);
            Assert.Equal((short)8, machine.SetupAdjustment);
            Assert.Equal((short)9, machine.RunningAdjustment);
            Assert.Equal((short)10, machine.RequestedStatus);
            Assert.Equal((short)11, machine.MachineStatus);
            Assert.Equal(12, machine.MachineScheduled.Value);
            Assert.Equal(13, machine.MachineConfig.Value);
            Assert.Equal((short)14, machine.MaxIdleTime);
            Assert.Equal(15, machine.OverbookSlack.Value);
            Assert.Equal(16, machine.LinkStatus.Value);
            Assert.Equal(17.7, machine.RunningRateLength);
            Assert.Equal((short)18, machine.RunningRateCount);
            Assert.Equal(19, machine.AverageRunningSpeed);
            Assert.Equal("20m", machine.MaximumSetupDuration);
            Assert.Equal(21, machine.MaxKicks);
            Assert.Equal(22, machine.BottleneckLimit);
            Assert.Equal(23, machine.StationdryLimit);
            Assert.Equal((short)24, machine.StationClass);
            Assert.Equal(25, machine.Conveyorized.Value);
            Assert.Equal((short)26, machine.LateSlackLimit);
            Assert.Equal("ClassA", machine.SpokenClass);
            Assert.Equal("Station Class Desc", machine.StationClassDescription);
            Assert.Equal(expectedData.First().Data.ConfigurationTimestamp, machine.ConfigurationTimestamp);
            Assert.Equal(expectedData.First().Data.DateTimeLastChange, machine.DateTimeLastChange);
            Assert.Equal(27, machine.DischargeDirection.Value);
            Assert.Equal(28, machine.DownTimeReasonDefault);
            Assert.Equal(29, machine.WasteReasonDefault);
            Assert.Equal(30.3, machine.MaxStackHeight);
            Assert.Equal(31, machine.AutoComplete.Value);
            Assert.Equal(32.2, machine.AverageWidth);
            Assert.Equal(33, machine.IsSlitter.Value);
            Assert.Equal(34, machine.RAOActive.Value);
            Assert.Equal(35, machine.DataInt2302);
            Assert.Equal(36, machine.PostDelay);
            Assert.Equal(37, machine.RestrictedFeedBackFlag);
            Assert.Equal(38, machine.UseDefProductionTimes);
            Assert.Equal(39, machine.CorrugatorPrefDateAdjustment);
            Assert.Equal("HostCode001", machine.HostMachineCode);
            Assert.Equal(40, machine.TagsNotPrintedFlag);
            Assert.Equal(41, machine.ScheduleExportFlag);
            Assert.Equal(42, machine.ReceivingMachineCompletionDelay);
            Assert.Equal(43.4, machine.AutomaticLockRegion);
            Assert.Equal(44, machine.DeletedFlag);
            Assert.Equal(45, machine.ArchiveFlag);
            Assert.Equal(46.5, machine.TargetrunSpeed);
            Assert.Equal(47, machine.TargetFeedsPerOpenHour);
            Assert.Equal(48, machine.ReceivingMachineFlag);
            Assert.Equal(49, machine.DefWasteReasonLink);
            Assert.Equal(50, machine.PhantomMachineLink);
            Assert.Equal(51, machine.PlantLink);
            Assert.Equal(48, machine.TargetFeedsPerAvailHour);
            Assert.Equal(49, machine.TargetFeedsPerRunHour);
            Assert.Equal(50, machine.TargetFeedsPerSetRunHour);
            Assert.Equal(51.1, machine.TargetAreaPerOpenHour);
            Assert.Equal(52.2, machine.TargetAreaPerAvailHour);
            Assert.Equal(53.3, machine.TargetAreaPerRunHour);
            Assert.Equal(54.4, machine.TargetAreaPerSetRunHour);
            Assert.Equal(57, machine.DefaultTargetSetupDuration);
            Assert.Equal(58, machine.DefaultScheduleStartHour);
            Assert.Equal(59, machine.DefaultScheduleDuration);
            Assert.Equal(60.5, machine.TargetSetupDurationCoefficient);
            Assert.Equal(61.6, machine.DefaultTargetRunRate);
            Assert.Equal(62.7, machine.BPDefaultRevenuePerHour);
            Assert.Equal(63.8, machine.BPAreaPerHour);
            Assert.Equal(64, machine.BaseSetupWasteFeeds);
            Assert.Equal(expectedData.First().Data.CostRolloverDate, machine.CostRolloverDate);
            Assert.Equal("BulkMachine001", machine.MachineID);
            Assert.Equal(true, machine.IsActive);
            _machineDaoMock.Verify(
                x => x.GetAllMachines(It.Is<string>(q => q.Contains("OFFSET 15 ROWS FETCH NEXT 5 ROWS ONLY"))),
                Times.Once);
        }

        [Fact]
        public async Task ProcessPostExport_CallsRepoAndReturnsTrue()
        {
            // Arrange
            var eventListener = new EventListenerDto();
            var eventStatus = new EventListenerStatusDto();
            var data = new List<ExportData<MachineDto>>
                {
                    new ExportData<MachineDto>
                    {
                        Data = new MachineDto
                        {
                            PlantId = "Plant001",
                            Defconfig = "SampleDefConfig",
                            MachineDescription = "Sample Machine Description",
                            MachineID = "BulkMachine001",
                            IsActive = true,
                            AreaLink = 1,
                            MachineType = 2,
                            CombinationsSupported = 3,
                            MaxPullAhead = 4,
                            MinBacklog = 5.5,
                            MaxBacklog = 6.6,
                            MaxColors = 7,
                            SetupAdjustment = 8,
                            RunningAdjustment = 9,
                            RequestedStatus = 10,
                            MachineStatus = 11,
                            MachineScheduled = 12,
                            MachineConfig = 13,
                            MaxIdleTime = 14,
                            OverbookSlack = 15,
                            LinkStatus = 16,
                            RunningRateLength = 17.7,
                            RunningRateCount = 18,
                            AverageRunningSpeed = 19,
                            MaximumSetupDuration = "20m",
                            MaxKicks = 21,
                            BottleneckLimit = 22,
                            StationdryLimit = 23,
                            StationClass = 24,
                            Conveyorized = 25,
                            LateSlackLimit = 26,
                            SpokenClass = "ClassA",
                            StationClassDescription = "Station Class Desc",
                            ConfigurationTimestamp = DateTime.UtcNow,
                            DateTimeLastChange = DateTime.UtcNow,
                            DischargeDirection = 27,
                            DownTimeReasonDefault = 28,
                            WasteReasonDefault = 29,
                            MaxStackHeight = 30.3,
                            AutoComplete = 31,
                            AverageWidth = 32.2,
                            IsSlitter = 33,
                            RAOActive = 34,
                            DataInt2302 = 35,
                            PostDelay = 36,
                            RestrictedFeedBackFlag = 37,
                            UseDefProductionTimes = 38,
                            CorrugatorPrefDateAdjustment = 39,
                            HostMachineCode = "HostCode001",
                            TagsNotPrintedFlag = 40,
                            ScheduleExportFlag = 41,
                            ReceivingMachineCompletionDelay = 42,
                            AutomaticLockRegion = 43.4,
                            DeletedFlag = 44,
                            ArchiveFlag = 45,
                            TargetrunSpeed = 46.5,
                            TargetFeedsPerOpenHour = 47,
                            ReceivingMachineFlag = 48,
                            DefWasteReasonLink = 49,
                            PhantomMachineLink = 50,
                            PlantLink = 51,
                            TargetFeedsPerAvailHour = 48,
                            TargetFeedsPerRunHour = 49,
                            TargetFeedsPerSetRunHour = 50,
                            TargetAreaPerOpenHour = 51.1,
                            TargetAreaPerAvailHour = 52.2,
                            TargetAreaPerRunHour = 53.3,
                            TargetAreaPerSetRunHour = 54.4,
                            DefaultTargetSetupDuration = 57,
                            DefaultScheduleStartHour = 58,
                            DefaultScheduleDuration = 59,
                            TargetSetupDurationCoefficient = 60.5,
                            DefaultTargetRunRate = 61.6,
                            BPDefaultRevenuePerHour = 62.7,
                            BPAreaPerHour = 63.8,
                            BaseSetupWasteFeeds = 64,
                            CostRolloverDate = DateTime.UtcNow
                        }
                    }
                };

            _machineRepoMock.Setup(r => r.UpdateMachineAsync(It.IsAny<List<MachineDto>>()))
                .ReturnsAsync(data.Select(d => d.Data).ToList());

            // Act
            var result = await _handler.ProcessPostExport(eventListener, eventStatus, data);

            // Assert
            Assert.True(result);
            _machineRepoMock.Verify(
                r => r.UpdateMachineAsync(It.Is<List<MachineDto>>(l => l.Count == 1 && l[0].MachineID == "BulkMachine001")),
                Times.Once);
        }

        [Fact]
        public async Task ProcessBulkPostExport_ReturnsTrue()
        {
            // Arrange
            var eventListener = new EventListenerDto();
            var eventStatus = new EventListenerStatusDto();
            var data = new List<ExportData<MachineDto>>
                {
                    new ExportData<MachineDto>
                    {
                        Data = new MachineDto
                        {
                            PlantId = "Plant001",
                            Defconfig = "SampleDefConfig",
                            MachineDescription = "Sample Machine Description",
                            MachineID = "BulkMachine001",
                            IsActive = true,
                            AreaLink = 1,
                            MachineType = 2,
                            CombinationsSupported = 3,
                            MaxPullAhead = 4,
                            MinBacklog = 5.5,
                            MaxBacklog = 6.6,
                            MaxColors = 7,
                            SetupAdjustment = 8,
                            RunningAdjustment = 9,
                            RequestedStatus = 10,
                            MachineStatus = 11,
                            MachineScheduled = 12,
                            MachineConfig = 13,
                            MaxIdleTime = 14,
                            OverbookSlack = 15,
                            LinkStatus = 16,
                            RunningRateLength = 17.7,
                            RunningRateCount = 18,
                            AverageRunningSpeed = 19,
                            MaximumSetupDuration = "20m",
                            MaxKicks = 21,
                            BottleneckLimit = 22,
                            StationdryLimit = 23,
                            StationClass = 24,
                            Conveyorized = 25,
                            LateSlackLimit = 26,
                            SpokenClass = "ClassA",
                            StationClassDescription = "Station Class Desc",
                            ConfigurationTimestamp = DateTime.UtcNow,
                            DateTimeLastChange = DateTime.UtcNow,
                            DischargeDirection = 27,
                            DownTimeReasonDefault = 28,
                            WasteReasonDefault = 29,
                            MaxStackHeight = 30.3,
                            AutoComplete = 31,
                            AverageWidth = 32.2,
                            IsSlitter = 33,
                            RAOActive = 34,
                            DataInt2302 = 35,
                            PostDelay = 36,
                            RestrictedFeedBackFlag = 37,
                            UseDefProductionTimes = 38,
                            CorrugatorPrefDateAdjustment = 39,
                            HostMachineCode = "HostCode001",
                            TagsNotPrintedFlag = 40,
                            ScheduleExportFlag = 41,
                            ReceivingMachineCompletionDelay = 42,
                            AutomaticLockRegion = 43.4,
                            DeletedFlag = 44,
                            ArchiveFlag = 45,
                            TargetrunSpeed = 46.5,
                            TargetFeedsPerOpenHour = 47,
                            ReceivingMachineFlag = 48,
                            DefWasteReasonLink = 49,
                            PhantomMachineLink = 50,
                            PlantLink = 51,
                            TargetFeedsPerAvailHour = 48,
                            TargetFeedsPerRunHour = 49,
                            TargetFeedsPerSetRunHour = 50,
                            TargetAreaPerOpenHour = 51.1,
                            TargetAreaPerAvailHour = 52.2,
                            TargetAreaPerRunHour = 53.3,
                            TargetAreaPerSetRunHour = 54.4,
                            DefaultTargetSetupDuration = 57,
                            DefaultScheduleStartHour = 58,
                            DefaultScheduleDuration = 59,
                            TargetSetupDurationCoefficient = 60.5,
                            DefaultTargetRunRate = 61.6,
                            BPDefaultRevenuePerHour = 62.7,
                            BPAreaPerHour = 63.8,
                            BaseSetupWasteFeeds = 64,
                            CostRolloverDate = DateTime.UtcNow

                        }
                    }
                };


            // Act
            var result = await _handler.ProcessBulkPostExport(eventListener, eventStatus, data);

            // Assert
            Assert.True(result);
        }
    }
}
