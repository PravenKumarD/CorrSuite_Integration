using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using corr.integration.infrastructure.ctidbrepo;
using Moq;

namespace corr.integration.core.handler.Tests
{
    public class UsersExportDataHandlerTests
    {
        private readonly Mock<IUsersDao> _usersDaoMock;
        private readonly Mock<IUsersRepo> _usersRepoMock;
        private readonly UsersExportDataHandler _handler;

        public UsersExportDataHandlerTests()
        {
            _usersDaoMock = new Mock<IUsersDao>();
            _usersRepoMock = new Mock<IUsersRepo>();
            _handler = new UsersExportDataHandler(_usersDaoMock.Object, _usersRepoMock.Object);
        }

        [Fact]
        public async Task GetDataForExport_ReturnsProcessedUsers_WithHashedPasswordAndApprovalFlag()
        {
            // Arrange
            var eventListener = new EventListenerDto
            {
                BatchSize = 2,
                EventListenerConfig = new EventListenerConfigDto { Data = "SELECT * FROM Users" }
            };

            var eventStatus = new EventListenerStatusDto();
            var transaction = new ExportTransactionDto();

            var users = new List<ExportData<UsersDto>>
            {
                new ExportData<UsersDto> { Data = new UsersDto { UserLink = 1, FirstName = "John", LastName = "Wan" ,UserPassword = "plainpass" , SupervisorFlag = 1 , AccessibleFormlist = "testAccessibleFormlist" , ApprovalAuthorityIndicator = true,
                CreatedDate = new DateTime(2025, 9, 2, 8, 30, 0), ArchiveFlag = 0, DataInt2305 = 0, DateLastModified = new DateTime(2025, 9, 2, 8, 30, 0), DefaultWorkType = 1, DeletedFlag = 0, Email = "testEmail", EntityId = "testEnityId", IsActive = true,
                MultiplePlantAccessFlag = 1, IsEmployee = 1, MiddleName = "testMiddleName", ModifiedDate = new DateTime(2025, 9, 2, 8, 30, 0), Phone = "testPhone", PlantId = "1", PlantLink = 1, UserID = "testUserId"} }
               
            };

            _usersDaoMock.Setup(d => d.GetAllUsers(It.IsAny<string>()))
                .ReturnsAsync(users);

            // Act
            var result = await _handler.GetDataForExport(eventListener, eventStatus, transaction);

            // Assert
            Assert.Equal(1, result.Count);
            Assert.StartsWith("{md5}", result[0].Data.UserPassword); // password was hashed
            Assert.True(result[0].Data.ApprovalAuthorityIndicator);   // supervisor flag = 1
            Assert.Equal("testEnityId", result.First().Data.EntityId);
            Assert.Equal(1, result[0].Data.UserLink);
            Assert.Equal(1, result[0].Data.PlantLink);
            Assert.Equal("testUserId", result[0].Data.UserID);
            Assert.Equal("John", result[0].Data.FirstName);
            Assert.Equal("Wan", result[0].Data.LastName);
            Assert.Equal("testMiddleName", result[0].Data.MiddleName);
            Assert.StartsWith("{md5}", result[0].Data.UserPassword);
            Assert.Equal((short)1, result[0].Data.SupervisorFlag);
            Assert.True(result[0].Data.ApprovalAuthorityIndicator);
            Assert.Equal("testAccessibleFormlist", result[0].Data.AccessibleFormlist);
            Assert.Equal("testEmail", result[0].Data.Email);
            Assert.Equal("testPhone", result[0].Data.Phone);
            Assert.Equal(0, result[0].Data.DataInt2305);
            Assert.Equal(0, result[0].Data.DeletedFlag);
            Assert.Equal(0, result[0].Data.ArchiveFlag);
            Assert.Equal(1, result[0].Data.MultiplePlantAccessFlag);
            Assert.Equal(1, result[0].Data.IsEmployee);
            Assert.Equal(1, result[0].Data.DefaultWorkType);
            Assert.Equal(new DateTime(2025, 9, 2, 8, 30, 0), result[0].Data.CreatedDate);
            Assert.Equal(new DateTime(2025, 9, 2, 8, 30, 0), result[0].Data.ModifiedDate);
            Assert.Equal(new DateTime(2025, 9, 2, 8, 30, 0), result[0].Data.DateLastModified);
            Assert.True(result[0].Data.IsActive);

            
            _usersDaoMock.Verify(
                d => d.GetAllUsers(It.Is<string>(q => q.Contains("OFFSET 0 ROWS FETCH NEXT 2 ROWS ONLY"))),
                Times.Once);
        }

        [Fact]
        public async Task GetBulkDataForExport_UsesOffsetAndProcessesUsers()
        {
            // Arrange
            var eventListener = new EventListenerDto
            {
                BatchSize = 3,
                EventListenerConfig = new EventListenerConfigDto { Data = "SELECT * FROM Users" }
            };

            var eventStatus = new EventListenerStatusDto { Pointer = 5 };
            var transaction = new ExportTransactionDto();

            var users = new List<ExportData<UsersDto>>
            {
                new ExportData<UsersDto> { Data = new UsersDto { UserLink = 1, FirstName = "John", LastName = "Wan" ,UserPassword = "bulkpass" , SupervisorFlag = 1 , AccessibleFormlist = "testAccessibleFormlist" , ApprovalAuthorityIndicator = true,
                CreatedDate = new DateTime(2025, 9, 2, 8, 30, 0), ArchiveFlag = 0, DataInt2305 = 0, DateLastModified = new DateTime(2025, 9, 2, 8, 30, 0), DefaultWorkType = 1, DeletedFlag = 0, Email = "testEmail", EntityId = "testEnityId", IsActive = true,
                MultiplePlantAccessFlag = 1, IsEmployee = 1, MiddleName = "testMiddleName", ModifiedDate = new DateTime(2025, 9, 2, 8, 30, 0), Phone = "testPhone", PlantId = "1", PlantLink = 1, UserID = "testUserId"} }
            };

            _usersDaoMock.Setup(d => d.GetAllUsers(It.IsAny<string>()))
                .ReturnsAsync(users);

            // Act
            var result = await _handler.GetBulkDataForExport(eventListener, eventStatus, transaction);

            // Assert
            Assert.Single(result);
            Assert.True(result[0].Data.ApprovalAuthorityIndicator);
            Assert.Equal("testEnityId", result.First().Data.EntityId);
            Assert.Equal(1, result[0].Data.UserLink);
            Assert.Equal(1, result[0].Data.PlantLink);
            Assert.Equal("testUserId", result[0].Data.UserID);
            Assert.Equal("John", result[0].Data.FirstName);
            Assert.Equal("Wan", result[0].Data.LastName);
            Assert.Equal("testMiddleName", result[0].Data.MiddleName);
            Assert.StartsWith("{md5}", result[0].Data.UserPassword);
            Assert.Equal((short)1, result[0].Data.SupervisorFlag);
            Assert.True(result[0].Data.ApprovalAuthorityIndicator);
            Assert.Equal("testAccessibleFormlist", result[0].Data.AccessibleFormlist);
            Assert.Equal("testEmail", result[0].Data.Email);
            Assert.Equal("testPhone", result[0].Data.Phone);
            Assert.Equal(0, result[0].Data.DataInt2305);
            Assert.Equal(0, result[0].Data.DeletedFlag);
            Assert.Equal(0, result[0].Data.ArchiveFlag);
            Assert.Equal(1, result[0].Data.MultiplePlantAccessFlag);
            Assert.Equal(1, result[0].Data.IsEmployee);
            Assert.Equal(1, result[0].Data.DefaultWorkType);
            Assert.Equal(new DateTime(2025, 9, 2, 8, 30, 0), result[0].Data.CreatedDate);
            Assert.Equal(new DateTime(2025, 9, 2, 8, 30, 0), result[0].Data.ModifiedDate);
            Assert.Equal(new DateTime(2025, 9, 2, 8, 30, 0), result[0].Data.DateLastModified);
            Assert.True(result[0].Data.IsActive);
            _usersDaoMock.Verify(
                d => d.GetAllUsers(It.Is<string>(q => q.Contains("OFFSET 5 ROWS FETCH NEXT 3 ROWS ONLY"))),
                Times.Once);
        }

        [Fact]
        public async Task ProcessPostExport_CallsRepoAndReturnsTrue()
        {
            // Arrange
            var eventListener = new EventListenerDto();
            var eventStatus = new EventListenerStatusDto();
            var data = new List<ExportData<UsersDto>>
            {
                 new ExportData<UsersDto> { Data = new UsersDto { UserLink = 1, FirstName = "John", LastName = "Wan" ,UserPassword = "bulkpass" , SupervisorFlag = 1 , AccessibleFormlist = "testAccessibleFormlist" , ApprovalAuthorityIndicator = true,
                CreatedDate = new DateTime(2025, 9, 2, 8, 30, 0), ArchiveFlag = 0, DataInt2305 = 0, DateLastModified = new DateTime(2025, 9, 2, 8, 30, 0), DefaultWorkType = 1, DeletedFlag = 0, Email = "testEmail", EntityId = "testEnityId", IsActive = true,
                MultiplePlantAccessFlag = 1, IsEmployee = 1, MiddleName = "testMiddleName", ModifiedDate = new DateTime(2025, 9, 2, 8, 30, 0), Phone = "testPhone", PlantId = "1", PlantLink = 1, UserID = "testUserId"} }
            };

            _usersRepoMock.Setup(r => r.UpdateUsersAsync(It.IsAny<List<UsersDto>>()))
                .ReturnsAsync(data.Select(d => d.Data).ToList());

            // Act
            var result = await _handler.ProcessPostExport(eventListener, eventStatus, data);

            // Assert
            Assert.True(result);
            _usersRepoMock.Verify(
                r => r.UpdateUsersAsync(It.Is<List<UsersDto>>(l => l.Count == 1 && l[0].UserLink == 1)),
                Times.Once);
        }

        [Fact]
        public async Task ProcessBulkPostExport_AlwaysReturnsTrue()
        {
            // Arrange
            var eventListener = new EventListenerDto();
            var eventStatus = new EventListenerStatusDto();
            var data = new List<ExportData<UsersDto>>
            {
                 new ExportData<UsersDto> { Data = new UsersDto { UserLink = 1, FirstName = "John", LastName = "Wan" ,UserPassword = "bulkpass" , SupervisorFlag = 1 , AccessibleFormlist = "testAccessibleFormlist" , ApprovalAuthorityIndicator = true,
                CreatedDate = new DateTime(2025, 9, 2, 8, 30, 0), ArchiveFlag = 0, DataInt2305 = 0, DateLastModified = new DateTime(2025, 9, 2, 8, 30, 0), DefaultWorkType = 1, DeletedFlag = 0, Email = "testEmail", EntityId = "testEnityId", IsActive = true,
                MultiplePlantAccessFlag = 1, IsEmployee = 1, MiddleName = "testMiddleName", ModifiedDate = new DateTime(2025, 9, 2, 8, 30, 0), Phone = "testPhone", PlantId = "1", PlantLink = 1, UserID = "testUserId"} }
            };

            // Act
            var result = await _handler.ProcessBulkPostExport(eventListener, eventStatus, data);

            // Assert
            Assert.True(result);
        }
    }
}
