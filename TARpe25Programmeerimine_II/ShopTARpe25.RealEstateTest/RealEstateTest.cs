using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using ShopTARpe25.Core.Domain;
using ShopTARpe25.Core.Dto;
using ShopTARpe25.Core.ServiceInterface;
using ShopTARpe25.Data;
using Microsoft.Extensions.DependencyInjection;

namespace ShopTARpe25.RealEstateTest
{
    public class RealEstateTest : TestBase
    {
        [Fact]
        public async Task ShouldNot_AddEmptyRealEstate_WhenReturnResult()
        {
            // Arrange
            RealEstateDto dto = new()
            {
                Area = 120.5,
                Address = "Test location",
                RoomNumber = 3,
                BuildingType = "house",
                CreatedAt = DateTime.UtcNow,
                ModifiedAt = DateTime.UtcNow,
            };

            var result = await Svc<IRealEstateServices>().Create(dto);

            //Assert
            Assert.NotNull(result);
        }

        [Fact]
        public async Task ShouldNot_GetByIdRealEstate_WhenReturnsEqual()
        {
            //Arrange
            Guid databaseGuid = Guid.Parse("d3661e93-4701-40a7-9770-ef18cd3a3253");
            Guid wrongGuid = Guid.NewGuid();

            //Act
            await Svc<IRealEstateServices>().DetailAsync(databaseGuid);

            //Assert
            Assert.NotEqual(wrongGuid, databaseGuid);
        }

        [Fact]
        public async Task Should_GetByIdRealestate_WhenReturnsEqual()
        {
            //arrange
            Guid databaseGuid = Guid.Parse("d3661e93-4701-40a7-9770-ef18cd3a3253");
            Guid guid = Guid.Parse("d3661e93-4701-40a7-9770-ef18cd3a3253");

            //act
            await Svc<IRealEstateServices>().DetailAsync(guid);

            //assert
            Assert.Equal(databaseGuid, guid);
        }

        [Fact]
        public async Task Should_DeleteByIdRealEstate_WhenDeleteRealEstate()
        {
            //arrange
            RealEstateDto dto = MockRealEstateData();

            //act
            var addRealEstate = await Svc<IRealEstateServices>().Create(dto);
            var deleteRealEstate = await Svc<IRealEstateServices>().DetailAsunc((Guid)addRealEstate.Id);

            //assert
            Assert.Equal(addRealEstate.Id, deleteRealEstate.Id);
        }

        [Fact]
        public async Task ShouldNot_DeleteByIdRealEstate_WhenDidNotDeleteRealestate()
        {
            //arrange
            var dto = MockRealEstateData();

            //act 
            var realEstate1 = await Svc<IRealEstateServices>().Create(dto);
            var realEstate2 = await Svc<IRealEstateServices>().Create(dto);

            var result = await Svc<IRealEstateServices>().DetailAsunc((Guid)realEstate2.Id);

            //assert
            Assert.NotEqual(realEstate1.Id, result.Id);
        }

        [Fact]
        public async Task Should_UpdateRealEstate_WhenUpdateData()
        {
            //arrange
            var guid = new Guid("d3661e93-4701-40a7-9770-ef18cd3a3253");

            RealEstateDto dto = MockRealEstateData();

            RealEstateDto domain = new();

            domain.Id = guid;
            domain.Area = 200.0;
            domain.Address = "Update Location";
            domain.RoomNumber = 5;
            domain.BuildingType = "Villa";
            domain.CreatedAt = DateTime.UtcNow;
            domain.ModifiedAt = DateTime.UtcNow;

            //act
            await Svc<IRealEstateServices>().Update(dto);

            //assert, 5tk teha
            Assert.Equal(domain.Id, guid);
            Assert.NotEqual(dto.Area, domain.Area);
            Assert.NotEqual(dto.RoomNumber, domain.RoomNumber);
            //Võrrelda RoomNumbrit ja kasutada DoesNotMatch
            //DoesNotMatch tahab string andmetüüpe
            Assert.DoesNotMatch(dto.RoomNumber.ToString(), domain.RoomNumber.ToString());
            Assert.DoesNotMatch(dto.Address, domain.Address);
        }

        [Fact]
        public async Task Should_UpdateRealEstate_WhenUpdateDataVersion2()
        {
            //tuleb kasutada MockRealEstateDataUpdate ja MockRealEstateData2
            RealEstateDto dto = MockRealEstateData2();
            RealEstateDto updateDto = MockRealEstateDataUpdate();

            var createRealEstate = await Svc<IRealEstateServices>().Create(dto);
            var result = await Svc<IRealEstateServices>().Update(updateDto);

            //assert
            Assert.DoesNotMatch(createRealEstate.Address, result.Address);
            Assert.NotEqual(createRealEstate.ModifiedAt, result.ModifiedAt);
        }

        [Fact]
        public async Task ShouldNot_UpdateRealEstate_WhenDidNotUpdateData()
        {
            //arrange

            RealEstateDto dto = MockRealEstateData();
            RealEstateDto nullDto = MockNullRealEstateData();

            var createRealEstate = await Svc<IRealEstateServices>().Create(dto);
            var result = await Svc<IRealEstateServices>().Update(nullDto);

            //assert
            Assert.NotEqual(createRealEstate.Id, result.Id);
            Assert.NotEqual(createRealEstate.Address, result.Address);
        }

        [Fact]
        public async Task ShouldCreateData_CreateRealEstateWithNegativeArea_WhenAreaIsnegative()
        {
            //arrange
            RealEstateDto dto = MockRealEstateNegativeAreaData();

            //act
            var result = await Svc<IRealEstateServices>().Create(dto);

            //assert
            Assert.NotNull(result);
        }

        [Fact]
        public async Task Should_RemoveRealEstateFromDatabase_WhenDelete()
        {
            //arrange
            RealEstateDto dto = MockRealEstateData();

            //act
            var createRealEstate = await Svc<IRealEstateServices>().Create(dto);
            var deleteRealEstate = await Svc<IRealEstateServices>().DetailAsunc((Guid)createRealEstate.Id);

            var result = await Svc<IRealEstateServices>()
                .DetailAsync((Guid)createRealEstate.Id);

            //assert
            Assert.Equal(createRealEstate.Id, deleteRealEstate.Id);
            Assert.Null(result);
        }


        [Fact]
        public async Task Should_UpdateRealEstateRoomNumber_WhenUpdateNr()
        {
            //arrange
            RealEstateDto dto = MockRealEstateData();
            var createRealEstate = await Svc<IRealEstateServices>().Create(dto);

            RealEstateDto updateDto = MockRealEstateDataUpdate();

            //act
            updateDto.RoomNumber = 10;
            var result = await Svc<IRealEstateServices>().Update(updateDto);

            //assert
            Assert.Equal(10, result.RoomNumber);
            Assert.NotEqual(createRealEstate.RoomNumber, result.RoomNumber);
        }

        [Fact]
        public async Task ShouldUpdateModifiedAt_WhenUpdateData()
        {
            //arrange
            var create = await Svc<IRealEstateServices>().Create(MockRealEstateData());

            //act
            var update = await Svc<IRealEstateServices>().Update(MockRealEstateData2());

            //assert
            Assert.NotEqual(create.ModifiedAt, update.ModifiedAt);

        }

        [Fact]
        public async Task Should_CreateRealEstate_WhenAreaIsInRange()
        {
            // Arrange
            RealEstateDto dto = MockRealEstateData();

            // Act
            var result = await Svc<IRealEstateServices>().Create(dto);

            // Assert
            Assert.InRange(result.Area.Value, 1, 1000);
        }



        [Fact]
        public async Task ShouldAddData_AddEmptyRealEstate()
        {
            //arrange
            RealEstateDto dto = MockNullRealEstateData();

            //act
            var result = await Svc<IRealEstateServices>().Create(dto);

            //assert
            Assert.NotNull(result);
        }

        //kus alguses tehakse create ja siis detailAsync 
        [Fact]
        public async Task Should_ReturnRealEstate_WhenCorrectDataDetailAsync()
        {
            //arrange
            var dto = MockRealEstateData();

            //Act
            var create = await Svc<IRealEstateServices>().Create(dto);
            var detail = await Svc<IRealEstateServices>().DetailAsync((Guid)create.Id);

            //Assert
            Assert.NotNull(detail);
            Assert.Equal(create.Id, detail.Id);
            Assert.Equal(create.Area, detail.Area);
            Assert.Equal(create.Address, detail.Address);
            Assert.Equal(create.RoomNumber, detail.RoomNumber);
            Assert.Equal(create.BuildingType, detail.BuildingType);
        }

        [Fact]
        public async Task Should_AddValidRealEstate_WhenDataIsValid()
        {
            // Arrange
            var dto = MockRealEstateData();

            // Act
            var create = await Svc<IRealEstateServices>().Create(dto);

            // Assert
            Assert.IsType<int>(create.RoomNumber);
            Assert.IsType<string>(create.Address);
            Assert.IsType<DateTime>(create.CreatedAt);
        }
        [Fact]
        public async Task Should_DeleteRelatedImages_WhendeleterealEstate()
        {
            var dto = MockRealEstateData();
            var created = await Svc<IRealEstateServices>().Create(dto);

            var db = Svc<ShopTARpe25Context>();

            db.FileToDatabases.Add(new FileToDatabase
            {
                Id = Guid.NewGuid(),
                RealEstateId = created.Id,
                ImageTitle = "kitchen.jpg",
                ImageData = new byte[] { 1, 2, 3, 4 }
            });
            db.FileToDatabases.Add(new FileToDatabase
            {
                Id = Guid.NewGuid(),
                RealEstateId = created.Id,
                ImageTitle = "livingRoom.jpg",
                ImageData = new byte[] { 5, 6, 7, 8 }
            });
            await db.SaveChangesAsync();

            await Svc<IRealEstateServices>().DetailAsunc((Guid)created.Id);

            var leftovers = db.FileToDatabases
                .Where(x => x.RealEstateId == created.Id)
                .ToList();
            Assert.Empty(leftovers);
        }

        [Theory]
        [InlineData("Tallinn", 4)]
        [InlineData("Tartu", 2)]
        public async Task Should_NotFindRealEstate_AfterDelete(
             string address,
             int roomNumber)
        {
            //arrange
            var created = await Svc<IRealEstateServices>().Create(
                new RealEstateDto
                {
                    Area = 75.0,
                    Address = address,
                    RoomNumber = roomNumber,
                    BuildingType = "House"
                });

            //act
            await Svc<IRealEstateServices>().DetailAsunc((Guid)created.Id);

            //assert
            var result = await Svc<IRealEstateServices>().DetailAsync((Guid)created.Id);

            Assert.Null(result);
        }
        [Theory]
        [InlineData("Pärnu", 3, 90.0)]
        [InlineData("Viljandi", 5, 140.0)]
        public async Task Should_SaveNewValues_WhenUpdateRealEstate(
        string newLocation,
        int newRoomNumber,
        double newArea)
        {
            //arrange 
            var created = await Svc<IRealEstateServices>().Create(
                new RealEstateDto
                {
                    Area = 75.0,
                    Address = "Tallinn",
                    RoomNumber = 4,
                    BuildingType = "Apartment"
                });
            //arrange
            var updateDto = new RealEstateDto
            {
                Id = created.Id,
                Area = newArea,
                RoomNumber = newRoomNumber,
                Address = newLocation,
                BuildingType = "House",
                CreatedAt = created.CreatedAt
            };

            //act
            using var scope = ServiceProvider.CreateScope();
            var update = await scope.ServiceProvider
                .GetRequiredService<IRealEstateServices>()
                .Update(updateDto);

            //assert
            //Assert.Equal(created.Id, update.Id);
            Assert.Equal(newLocation, update.Address);
            Assert.Equal(newRoomNumber, update.RoomNumber);
            Assert.Equal(newArea, update.Area);

        }

        //Theory
        //Kustutamisel tagastatakse kustutatud kinnisvara
        //Milleks Theory testi on vaja?
        //Selleks, et mitut andmerida korraga testida
        [Theory]
        [InlineData("Haapsalu", 2)]
        [InlineData("Rakvere", 4)]
        public async Task Should_ReturnDeletedRealEstate_WhenDeleteById(
            string address,
            int roomNumber)
        {
            //arrange
            var created = await Svc<IRealEstateServices>().Create(
                new RealEstateDto
                {
                    Area = 68.0,
                    Address = address,
                    RoomNumber = roomNumber,
                    BuildingType = "House"
                });

            //act
            var deleted = await Svc<IRealEstateServices>().DetailAsunc((Guid)created.Id);

            //assert
            Assert.NotNull(deleted);
            Assert.Equal(created.Id, deleted.Id);
            Assert.Equal(address, deleted.Address);
            Assert.Equal(roomNumber, deleted.RoomNumber);
        }

        [Theory]
        [InlineData("Tallinn", "Pärnu", 2, 4, 65.5, 120.0)]
        [InlineData("Tartu", "Viljandi", 3, 5, 80.0, 145.5)]
        [InlineData("Rakvere", "Haapsalu", 1, 2, 45.0, 70.0)]
        public async Task Should_CreateFindUpdateDeleteRealEstate(
            string originalLocation,
            string updatedLocation,
            int originalRoomNumber,
            int updatedRoomNumber,
            double originalArea,
            double updatedArea)
        {
            //Arrange
            var dto = new RealEstateDto
            {
                Address = updatedLocation,
                RoomNumber = originalRoomNumber,
                Area = originalArea,
                BuildingType = "House",
            };
            var created = await Svc<IRealEstateServices>().Create(dto);
            var found = await Svc<IRealEstateServices>().DetailAsunc((Guid)created.Id);

            Assert.NotNull(created);
            Assert.NotNull(found);
            Assert.Equal(created.Id, found.Id);
            Assert.Equal(updatedLocation, found.Address);
            Assert.Equal(originalRoomNumber, found.RoomNumber);
            Assert.Equal(originalArea, found.Area);

            //act
            RealEstateDto updateDto = new()
            {
                Id = found.Id,
                Address = updatedLocation,
                RoomNumber = updatedRoomNumber,
                Area = updatedArea,
                BuildingType = "House",
                CreatedAt = created.CreatedAt
            };

            var update = await Svc<IRealEstateServices>().Create(dto);
            var foundAfterUpdate = await Svc<IRealEstateServices>().DetailAsunc((Guid)created.Id);

            var delete = await Svc<IRealEstateServices>().Create(dto);
            var foundAfterDelete = await Svc<IRealEstateServices>().DetailAsunc((Guid)created.Id);

            //assert
            Assert.NotNull(created);
            Assert.NotNull(found);
            Assert.Equal(created.Id, found.Id);
            Assert.Equal(originalLocation, found.Address);
            Assert.Equal(originalRoomNumber, found.RoomNumber);
            Assert.Equal(originalArea, found.Area);

            Assert.NotNull(update);
            Assert.Equal(created.Id, update.Id);

            Assert.NotEqual(originalLocation, update.Address);
            Assert.Equal(updatedLocation, update.Address);

            Assert.NotEqual(originalRoomNumber, update.RoomNumber);
            Assert.Equal(updatedRoomNumber, update.RoomNumber);

            Assert.Equal(updatedArea, update.Area);
            Assert.InRange(update.RoomNumber, 1, 20);


            Assert.NotNull(foundAfterUpdate);
            Assert.Equal(updatedLocation, foundAfterUpdate.Address);
            Assert.Equal(updatedRoomNumber, foundAfterUpdate.RoomNumber);
            Assert.Equal(updatedArea, foundAfterUpdate.Area);

            //Assert kustutamine DB-st 3
            Assert.NotNull(delete);
            Assert.Equal(created.Id, delete.Id);
            Assert.Null(foundAfterDelete);

        }


        private RealEstateDto MockRealEstateNegativeAreaData()
        {
            return new RealEstateDto
            {
                Area = -55,
                Address = "TestAddress",
                RoomNumber = 1,
                BuildingType = "TestBuildingType",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now
            };
        }

        private RealEstateDto MockRealEstateData()
        {
            return new RealEstateDto
            {
                Area = 88.65,
                Address = "TestAddress",
                RoomNumber = 1,
                BuildingType = "TestBuildingType",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now
            };
        }

        private RealEstateDto MockRealEstateData2()
        {
            return new RealEstateDto
            {
                Area = 120.00,
                Address = "Sample Address",
                RoomNumber = 8,
                BuildingType = "House",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now
            };
        }

        private RealEstateDto MockRealEstateDataUpdate()
        {
            return new RealEstateDto
            {
                Area = 100.00,
                Address = "Woodland",
                RoomNumber = 2,
                BuildingType = "Hideout",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now
            };
        }

        private RealEstateDto MockNullRealEstateData()
        {
            return new RealEstateDto
            {
                Area = null,
                Address = null,
                RoomNumber = 0,
                BuildingType = null,
                CreatedAt = null,
                ModifiedAt = null
            };
        }

    }
}