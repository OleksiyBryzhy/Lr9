using AutoMapper;
using BLL.DTOs.Location;
using BLL.Services;
using BLL.Services.Interfaces;
using Catalog.DAL.Entities;
using Catalog.DAL.Repositories.Interfaces;
using Catalog.DAL.UnitOfWork;
using FluentAssertions;
using Moq;
using Xunit;
using System;

namespace Tests;

public class LocationServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<ILocationRepository> _locationRepositoryMock;
    private readonly IMapper _mapper;
    private readonly LocationService _service;

    public LocationServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _locationRepositoryMock = new Mock<ILocationRepository>();

        _unitOfWorkMock.Setup(u => u.Locations).Returns(_locationRepositoryMock.Object);

        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Location, LocationDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.LocationId));
            cfg.CreateMap<CreateLocationDTO, Location>();
            cfg.CreateMap<UpdateLocationDTO, Location>();
        });

        _mapper = config.CreateMapper();
        _service = new LocationService(_unitOfWorkMock.Object, _mapper);
    }

    [Fact]
    public void CreateLocation_ShouldCallRepositoryAndSave()
    {
        var dto = new CreateLocationDTO { Region = "R", City = "C", Street = "S", Coordinates = "x,y" };

        _service.CreateLocation(dto);

        _locationRepositoryMock.Verify(r => r.Create(It.IsAny<Location>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.Save(), Times.Once);
    }

    [Fact]
    public void UpdateLocation_ShouldUpdate_WhenExists()
    {
        var existing = new Location { LocationId = 1, Region = "R", City = "C" };
        var dto = new UpdateLocationDTO { Region = "R2", City = "C2", Street = "S2", Coordinates = "a,b" };

        _locationRepositoryMock.Setup(r => r.Get(1)).Returns(existing);

        _service.UpdateLocation(1, dto);

        _locationRepositoryMock.Verify(r => r.Update(existing), Times.Once);
        _unitOfWorkMock.Verify(u => u.Save(), Times.Once);
        existing.Region.Should().Be("R2");
        existing.City.Should().Be("C2");
    }

    [Fact]
    public void UpdateLocation_ShouldThrow_WhenNotFound()
    {
        _locationRepositoryMock.Setup(r => r.Get(99)).Returns((Location?)null);

        Action act = () => _service.UpdateLocation(99, new UpdateLocationDTO());

        act.Should().Throw<Exception>().WithMessage("Location with Id 99 not found.");
    }

    [Fact]
    public void GetById_ShouldReturnLocation_WhenExists()
    {
        var loc = new Location { LocationId = 1, Region = "R", City = "C", Street = "S", Coordinates = "c" };
        _locationRepositoryMock.Setup(r => r.Get(1)).Returns(loc);

        var result = _service.GetById(1);

        result.Should().NotBeNull();
        result.Id.Should().Be(1);
        result.City.Should().Be("C");
    }

    [Fact]
    public void Delete_ShouldRemoveLocation()
    {
        var loc = new Location { LocationId = 10 };

        _locationRepositoryMock.Setup(r => r.Get(10)).Returns(loc);

        _service.DeleteLocation(10);

        _locationRepositoryMock.Verify(r => r.Delete(10), Times.Once);
        _unitOfWorkMock.Verify(u => u.Save(), Times.Once);
    }
}
