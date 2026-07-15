package fmi.plovdiv.gym.controller;

import fmi.plovdiv.gym.dto.SignUpCreateDto;
import fmi.plovdiv.gym.dto.SignUpResponseDto;
import fmi.plovdiv.gym.entity.SignUpsForTraining;
import fmi.plovdiv.gym.mapper.SignUpForTrainingMapper;
import fmi.plovdiv.gym.service.SignUpForTrainingService;
import org.springframework.http.HttpStatus;
import org.springframework.web.bind.annotation.*;

import java.util.ArrayList;
import java.util.List;



@RestController
public class SignUpForTrainingController implements SignUpForTrainingApi {

    private final SignUpForTrainingService signUpService;

    public SignUpForTrainingController(SignUpForTrainingService signUpService) {
        this.signUpService = signUpService;
    }

    @Override
    public SignUpResponseDto create(SignUpCreateDto dto) {
        return SignUpForTrainingMapper.toResponseDto(
                signUpService.create(
                        dto.getHallId(),
                        dto.getProgramId(),
                        dto.getDate(),
                        dto.getTime(),
                        dto.getCustomerName()
                )
        );
    }

    @Override
    public SignUpResponseDto update(Long id, SignUpCreateDto dto) {
        return SignUpForTrainingMapper.toResponseDto(
                signUpService.update(
                        id,
                        dto.getHallId(),
                        dto.getProgramId(),
                        dto.getDate(),
                        dto.getTime(),
                        dto.getCustomerName()
                )
        );
    }

    @Override
    public SignUpResponseDto getById(Long id) {
        return SignUpForTrainingMapper.toResponseDto(
                signUpService.getById(id)
        );
    }

    public List<SignUpResponseDto> getAll() {

        List<SignUpsForTraining> signUps = signUpService.getAll();
        List<SignUpResponseDto> result = new ArrayList<>();

        for (SignUpsForTraining signUp : signUps) {
            SignUpResponseDto dto =
                    SignUpForTrainingMapper.toResponseDto(signUp);
            result.add(dto);
        }

        return result;
    }



    @Override
    @ResponseStatus(HttpStatus.NO_CONTENT)
    public void delete(Long id) {
        signUpService.delete(id);
    }
}