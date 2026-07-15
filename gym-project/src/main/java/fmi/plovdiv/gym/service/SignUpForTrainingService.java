package fmi.plovdiv.gym.service;
import fmi.plovdiv.gym.entity.SignUpsForTraining;

import java.time.LocalDate;
import java.time.LocalTime;
import java.util.List;


public interface SignUpForTrainingService {
    SignUpsForTraining create(
            Long hallId,
            Long programId,
            LocalDate date,
            LocalTime time,
            String customerName
    );

    SignUpsForTraining update(
            Long id,
            Long hallId,
            Long programId,
            LocalDate date,
            LocalTime time,
            String customerName
    );

    SignUpsForTraining getById(Long id);

    List<SignUpsForTraining> getAll();


    void delete(Long id);
}

