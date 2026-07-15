package fmi.plovdiv.gym.controller;

import fmi.plovdiv.gym.dto.SignUpCreateDto;
import fmi.plovdiv.gym.dto.SignUpResponseDto;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDate;
import java.util.List;

@RequestMapping("/signups")
public interface SignUpForTrainingApi {

    @PostMapping
    SignUpResponseDto create(@RequestBody SignUpCreateDto dto);

    @PutMapping("/{id}")
    SignUpResponseDto update(
            @PathVariable Long id,
            @RequestBody SignUpCreateDto dto
    );

    @GetMapping("/{id}")
    SignUpResponseDto getById(@PathVariable Long id);

    @GetMapping("/all")
    List<SignUpResponseDto> getAll();


    @DeleteMapping("/{id}")
    void delete(@PathVariable Long id);
}
