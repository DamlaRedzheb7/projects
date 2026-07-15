package fmi.plovdiv.gym.service;


import fmi.plovdiv.gym.Exception.ProgramNotFoundException;
import fmi.plovdiv.gym.dto.TrainingProgramCreateDto;
import fmi.plovdiv.gym.entity.TrainingProgram;
import fmi.plovdiv.gym.repository.TrainingProgramRepository;
import org.springframework.stereotype.Service;

import java.util.List;

@Service
public class TrainingProgramServiceImpl implements TrainingProgramService {
    private final TrainingProgramRepository trainingProgramRepository;


    public TrainingProgramServiceImpl(TrainingProgramRepository trainingProgramRepository) {
        this.trainingProgramRepository = trainingProgramRepository;
    }

    @Override
    public TrainingProgram create(TrainingProgramCreateDto dto) {
        TrainingProgram program = new TrainingProgram();
        program.setName(dto.getName());
        program.setType(dto.getType());
        program.setDurationMinutes(dto.getDurationMinutes());
        program.setCapacity(dto.getCapacity());

        return trainingProgramRepository.save(program);
    }

    @Override
    public TrainingProgram getById(Long id) {
        return trainingProgramRepository.findById(id).orElseThrow(ProgramNotFoundException::new);
    }

    @Override
    public List<TrainingProgram> getAll() {
        return trainingProgramRepository.findAll();
    }


    @Override
    public List<TrainingProgram> getByType(String type) {
        return trainingProgramRepository.findByType(type);
    }


    @Override
    public List<TrainingProgram> getByDuration(int durationMinutes) {
        return trainingProgramRepository.findByDurationMinutes(durationMinutes);
    }


    @Override
    public List<TrainingProgram> getByCapacity(int capacity) {
        return trainingProgramRepository.findByCapacity(capacity);
    }


    @Override
    public TrainingProgram update(Long id, TrainingProgramCreateDto dto) {
        TrainingProgram program = trainingProgramRepository.findById(id)
                .orElseThrow(ProgramNotFoundException::new);

        program.setName(dto.getName());
        program.setType(dto.getType());
        program.setDurationMinutes(dto.getDurationMinutes());
        program.setCapacity(dto.getCapacity());

        return trainingProgramRepository.save(program);
    }

    @Override
    public void delete(Long id) {
        if (!trainingProgramRepository.existsById(id)) {
            throw new RuntimeException("Program not found");
        }
        trainingProgramRepository.deleteById(id);
    }

}