package fmi.plovdiv.gym.mapper;

import fmi.plovdiv.gym.dto.GymHallCreateDto;
import fmi.plovdiv.gym.dto.GymHallResponseDto;
import fmi.plovdiv.gym.entity.GymHall;

public class GymHallMapper {


    public static GymHall toEntity(GymHallCreateDto dto) {
        GymHall hall = new GymHall();
        hall.setName(dto.getName());
        hall.setCity(dto.getCity());
        hall.setAddress(dto.getAddress());
        hall.setCapacity(dto.getCapacity());
        return hall;
    }


    public static GymHallResponseDto toResponseDto(GymHall hall) {
        GymHallResponseDto dto = new GymHallResponseDto();
        dto.setId(hall.getId());
        dto.setName(hall.getName());
        dto.setCity(hall.getCity());
        dto.setAddress(hall.getAddress());
        dto.setCapacity(hall.getCapacity());
        return dto;
    }
}