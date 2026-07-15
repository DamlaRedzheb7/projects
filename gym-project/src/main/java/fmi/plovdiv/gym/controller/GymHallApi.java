package fmi.plovdiv.gym.controller;

import fmi.plovdiv.gym.dto.GymHallCreateDto;
import fmi.plovdiv.gym.dto.GymHallResponseDto;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@RequestMapping("/halls")
public interface GymHallApi {

    @PostMapping
    GymHallResponseDto create(@RequestBody GymHallCreateDto dto);

    @PutMapping("/{id}")
    GymHallResponseDto update(@PathVariable Long id,
                              @RequestBody GymHallCreateDto dto);

    @GetMapping("/{id}")
    GymHallResponseDto getById(@PathVariable Long id);

    @GetMapping
    List<GymHallResponseDto> getAll();

    @DeleteMapping("/{id}")
    void delete(@PathVariable Long id);
}
