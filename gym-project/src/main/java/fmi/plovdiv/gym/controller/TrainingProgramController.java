package fmi.plovdiv.gym.controller;

import fmi.plovdiv.gym.dto.TrainingProgramCreateDto;
import fmi.plovdiv.gym.dto.TrainingProgramResponseDto;
import fmi.plovdiv.gym.entity.TrainingProgram;
import fmi.plovdiv.gym.mapper.TrainingProgramMapper;
import fmi.plovdiv.gym.service.TrainingProgramService;
import org.springframework.http.HttpStatus;
import org.springframework.web.bind.annotation.*;

import java.util.ArrayList;
import java.util.List;
@RestController
public class TrainingProgramController implements TrainingProgramApi {

    private final TrainingProgramService trainingProgramService;

    public TrainingProgramController(TrainingProgramService trainingProgramService) {
        this.trainingProgramService = trainingProgramService;
    }

    @Override
    public TrainingProgramResponseDto create(TrainingProgramCreateDto dto) {
        return TrainingProgramMapper.toResponseDto(
                trainingProgramService.create(dto)
        );
    }

    @Override
    public TrainingProgramResponseDto getById(Long id) {
        return TrainingProgramMapper.toResponseDto(
                trainingProgramService.getById(id)
        );
    }

    @GetMapping("/all")
    public List<TrainingProgramResponseDto> getAll() {

        List<TrainingProgram> programs = trainingProgramService.getAll();
        List<TrainingProgramResponseDto> result = new ArrayList<>();

        for (TrainingProgram program : programs) {
            TrainingProgramResponseDto dto =
                    TrainingProgramMapper.toResponseDto(program);
            result.add(dto);
        }

        return result;
    }

    @Override
    public TrainingProgramResponseDto update(Long id, TrainingProgramCreateDto dto) {
        return TrainingProgramMapper.toResponseDto(
                trainingProgramService.update(id, dto)
        );
    }

    @Override
    @ResponseStatus(HttpStatus.NO_CONTENT)
    public void delete(Long id) {
        trainingProgramService.delete(id);
    }
}

