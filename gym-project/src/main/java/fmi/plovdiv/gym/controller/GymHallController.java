package fmi.plovdiv.gym.controller;

import fmi.plovdiv.gym.entity.GymHall;
import fmi.plovdiv.gym.service.GymHallService;
import jakarta.validation.Valid;
import org.springframework.http.HttpStatus;
import org.springframework.web.bind.annotation.*;
import fmi.plovdiv.gym.dto.GymHallCreateDto;
import fmi.plovdiv.gym.dto.GymHallResponseDto;
import fmi.plovdiv.gym.mapper.GymHallMapper;


import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

@RestController
public class GymHallController implements GymHallApi {

    private final GymHallService gymHallService;

    public GymHallController(GymHallService gymHallService) {
        this.gymHallService = gymHallService;
    }

    @Override
    public GymHallResponseDto create(GymHallCreateDto dto) {
        return GymHallMapper.toResponseDto(
                gymHallService.create(dto)
        );
    }

    @Override
    public GymHallResponseDto update(Long id, GymHallCreateDto dto) {
        return GymHallMapper.toResponseDto(
                gymHallService.update(id, dto)
        );
    }

    @Override
    public GymHallResponseDto getById(Long id) {
        return GymHallMapper.toResponseDto(
                gymHallService.getById(id)
        );
    }

    @Override
    public List<GymHallResponseDto> getAll() {

        List<GymHall> halls = gymHallService.getAll();
        List<GymHallResponseDto> result = new ArrayList<>();

        for (GymHall hall : halls) {
            GymHallResponseDto dto = GymHallMapper.toResponseDto(hall);
            result.add(dto);
        }

        return result;
    }

    @Override
    @ResponseStatus(HttpStatus.NO_CONTENT)
    public void delete(Long id) {
        gymHallService.delete(id);
    }
}
