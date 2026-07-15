package fmi.plovdiv.gym.mapper;

import fmi.plovdiv.gym.dto.SignUpResponseDto;
import fmi.plovdiv.gym.entity.SignUpsForTraining;

public class SignUpForTrainingMapper {

    public static SignUpResponseDto toResponseDto(SignUpsForTraining signUp) {
        SignUpResponseDto dto = new SignUpResponseDto();
        dto.setId(signUp.getId());
        dto.setHallId(signUp.getHall().getId());
        dto.setProgramId(signUp.getProgram().getId());
        dto.setDate(signUp.getDate());
        dto.setTime(signUp.getTime());
        dto.setCustomerName(signUp.getCustomerName());
        dto.setHallId(signUp.getHall().getId());
        dto.setHallName(signUp.getHall().getName());
        dto.setProgramId(signUp.getProgram().getId());
        dto.setProgramName(signUp.getProgram().getName());
        return dto;
    }
}