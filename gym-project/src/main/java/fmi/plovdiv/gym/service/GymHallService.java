package fmi.plovdiv.gym.service;
import fmi.plovdiv.gym.dto.GymHallCreateDto;
import fmi.plovdiv.gym.entity.GymHall;
import java.util.List;

public interface GymHallService {
    public GymHall create(GymHallCreateDto dto);
    GymHall update(Long id, GymHallCreateDto dto);
    void delete(Long id);
    GymHall getById(Long id);

    List<GymHall> getAll();

    List<GymHall> getByCity(String city);

    List<GymHall> getByCapacity(int capacity);
}
