package fmi.plovdiv.gym.service;

import fmi.plovdiv.gym.Exception.HallNotFoundException;
import fmi.plovdiv.gym.dto.GymHallCreateDto;
import fmi.plovdiv.gym.mapper.GymHallMapper;
import fmi.plovdiv.gym.repository.GymHallRepository;
import fmi.plovdiv.gym.entity.GymHall;
import org.springframework.stereotype.Service;

import java.util.List;

@Service
public class GymHallServiceImpl implements GymHallService{
    private final GymHallRepository gymHallRepository;

    public GymHallServiceImpl(GymHallRepository gymHallRepository){
        this.gymHallRepository = gymHallRepository;
    }

    @Override
    public GymHall create(GymHallCreateDto dto) {
        GymHall hall = GymHallMapper.toEntity(dto);
        return gymHallRepository.save(hall);
    }

    @Override
    public GymHall getById(Long id){

        return gymHallRepository.findById(id).orElseThrow(HallNotFoundException::new);
    }

    @Override
    public List<GymHall> getAll(){
        return gymHallRepository.findAll();
    }

    @Override
    public List<GymHall> getByCity(String city){
        return gymHallRepository.findByCity(city);
    }

    @Override
    public List<GymHall> getByCapacity(int capacity){
        return gymHallRepository.findByCapacity(capacity);
    }
    @Override
    public GymHall update(Long id, GymHallCreateDto dto) {
        GymHall hall = gymHallRepository.findById(id)
                .orElseThrow(HallNotFoundException::new);

        hall.setName(dto.getName());
        hall.setCity(dto.getCity());
        hall.setAddress(dto.getAddress());
        hall.setCapacity(dto.getCapacity());

        return gymHallRepository.save(hall);
    }
    @Override
    public void delete(Long id) {
        if (!gymHallRepository.existsById(id)) {
            throw new RuntimeException("Hall not found");
        }
        gymHallRepository.deleteById(id);
    }
}
