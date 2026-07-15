package fmi.plovdiv.gym.mapper;

import fmi.plovdiv.gym.dto.TrainingProgramCreateDto;
import fmi.plovdiv.gym.dto.TrainingProgramResponseDto;
import fmi.plovdiv.gym.entity.TrainingProgram;

public class TrainingProgramMapper {

    public static TrainingProgram toEntity(TrainingProgramCreateDto dto) {
        TrainingProgram program = new TrainingProgram();
        program.setName(dto.getName());
        program.setType(dto.getType());
        program.setDurationMinutes(dto.getDurationMinutes());
        program.setCapacity(dto.getCapacity());
        return program;
    }

    public static TrainingProgramResponseDto toResponseDto(TrainingProgram program) {
        TrainingProgramResponseDto dto = new TrainingProgramResponseDto();
        dto.setId(program.getId());
        dto.setName(program.getName());
        dto.setType(program.getType());
        dto.setDurationMinutes(program.getDurationMinutes());
        dto.setCapacity(program.getCapacity());
        return dto;
    }
}
