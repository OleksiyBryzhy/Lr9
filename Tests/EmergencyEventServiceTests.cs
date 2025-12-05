using AutoMapper;
using BLL.DTOs.EmergencyEvent;
using BLL.Services;
using Catalog.DAL.Entities;
using Catalog.DAL.Repositories.Interfaces;
using Catalog.DAL.UnitOfWork;
using FluentAssertions;
using Moq;
using System;
using System.Collections.Generic;
using Xunit;

namespace Tests;

public class EmergencyEventServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IEmergencyEventRepository> _eventRepositoryMock;
    private readonly Mock<ILocationRepository> _locationRepositoryMock;
    private readonly IMapper _mapper;
    private readonly EmergencyEventService _service;

    public EmergencyEventServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _eventRepositoryMock = new Mock<IEmergencyEventRepository>();
        _locationRepositoryMock = new Mock<ILocationRepository>();

        _unitOfWorkMock.Setup(u => u.EmergencyEvents).Returns(_eventRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.Locations).Returns(_locationRepositoryMock.Object);

        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<EmergencyEvent, EmergencyEventDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.EmergencyEventId))
                .ForMember(dest => dest.LocationIds, opt => opt.MapFrom(src => src.Locations != null ? src.Locations.Select(l => l.LocationId) : new int[0]));
            cfg.CreateMap<CreateEmergencyEventDTO, EmergencyEvent>();
            cfg.CreateMap<UpdateEmergencyEventDTO, EmergencyEvent>();
        });

        _mapper = config.CreateMapper();
        _service = new EmergencyEventService(_unitOfWorkMock.Object, _mapper);
    }

    [Fact]
    public void CreateEvent_ShouldThrow_WhenSomeLocationNotFound()
    {
        var dto = new CreateEmergencyEventDTO
        {
            Title = "E",
            Type = "Fire",
            Description = "desc",
            StartTime = DateTime.Now,
            LocationIds = new List<int> { 1 }
        };


        _unitOfWorkMock.Setup(u => u.Locations.Get(1)).Returns((Location)null);
        Action act = () => _service.CreateEvent(dto);

        act.Should().Throw<Exception>().WithMessage("One or more provided LocationIds were not found.");
    }

    [Fact]
    public void CreateEvent_ShouldCallRepository_WhenValid()
    {
        var dto = new CreateEmergencyEventDTO
        {
            Title = "E",
            Type = "Fire",
            Description = "desc",
            StartTime = DateTime.Now,
            LocationIds = new List<int> { 1 }
        };

        var loc = new Location { LocationId = 1 };
        _unitOfWorkMock.Setup(u => u.Locations.Get(1)).Returns(loc);

        _service.CreateEvent(dto);

        _eventRepositoryMock.Verify(r => r.Create(It.IsAny<EmergencyEvent>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.Save(), Times.Once);
    }

    [Fact]
    public void GetActive_ShouldReturnMapped()
    {
        var ev = new EmergencyEvent { EmergencyEventId = 1, Title = "T", Status = "Active", Locations = new List<Location>() };
        _eventRepositoryMock.Setup(r => r.GetActive()).Returns(new List<EmergencyEvent> { ev });

        var res = _service.GetActive();

        res.Should().NotBeNull();
    }

    [Fact]
    public void UpdateEvent_ShouldThrow_WhenNotFound()
    {
        _eventRepositoryMock.Setup(r => r.Get(5)).Returns((EmergencyEvent)null);

        Action act = () => _service.UpdateEvent(5, new UpdateEmergencyEventDTO());

        act.Should().Throw<Exception>().WithMessage("EmergencyEvent with id 5 doesn't exist in db. Id: 5");
    }

    [Fact]
    public void DeleteEvent_ShouldCallRepository_WhenExists()
    {
        var ev = new EmergencyEvent { EmergencyEventId = 10 };
        _eventRepositoryMock.Setup(r => r.Get(10)).Returns(ev);

        _service.DeleteEvent(10);

        _eventRepositoryMock.Verify(r => r.Delete(10), Times.Once);
        _unitOfWorkMock.Verify(u => u.Save(), Times.Once);
    }
}
