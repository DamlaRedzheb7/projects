package fmi.plovdiv.gym.controller;


import fmi.plovdiv.gym.dto.TrainingProgramCreateDto;
import fmi.plovdiv.gym.dto.TrainingProgramResponseDto;
import jakarta.validation.Valid;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@RequestMapping("/programs")
public interface TrainingProgramApi {

    @PostMapping
    TrainingProgramResponseDto create(
            @RequestBody @Valid TrainingProgramCreateDto dto
    );

    @GetMapping("/{id}")
    TrainingProgramResponseDto getById(@PathVariable Long id);

    @GetMapping
    List<TrainingProgramResponseDto> getAll();

    @PutMapping("/{id}")
    TrainingProgramResponseDto update(
            @PathVariable Long id,
            @RequestBody @Valid TrainingProgramCreateDto dto
    );

    @DeleteMapping("/{id}")
    void delete(@PathVariable Long id);
}
