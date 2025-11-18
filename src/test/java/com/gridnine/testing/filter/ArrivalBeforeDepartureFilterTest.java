package com.gridnine.testing.filter;

import com.gridnine.testing.model.Flight;
import com.gridnine.testing.model.Segment;
import org.junit.jupiter.api.Test;

import java.time.LocalDateTime;
import java.util.List;

import static org.assertj.core.api.Assertions.assertThat;

class ArrivalBeforeDepartureFilterTest {

    private final ArrivalBeforeDepartureFilter filter = new ArrivalBeforeDepartureFilter();

    @Test
    void shouldFilterOutFlightsWithArrivalBeforeDeparture() {
        LocalDateTime now = LocalDateTime.now();

        Flight invalidFlight = new Flight(List.of(new Segment(now, now.minusHours(2))));
        Flight validFlight = new Flight(List.of(new Segment(now, now.plusHours(2))));

        List<Flight> result = filter.filter(List.of(invalidFlight, validFlight));

        assertThat(result).containsExactly(validFlight);
    }

    @Test
    void shouldKeepValidMultiSegmentFlights() {
        LocalDateTime now = LocalDateTime.now();

        Flight flight = new Flight(List.of(
                new Segment(now, now.plusHours(2)),
                new Segment(now.plusHours(3), now.plusHours(5))
        ));

        List<Flight> result = filter.filter(List.of(flight));

        assertThat(result).containsExactly(flight);
    }

    @Test
    void shouldFilterOutMultiSegmentFlightWithAnyInvalidSegment() {
        LocalDateTime now = LocalDateTime.now();

        Flight flight = new Flight(List.of(
                new Segment(now, now.plusHours(2)),
                new Segment(now.plusHours(5), now.plusHours(3))
        ));

        List<Flight> result = filter.filter(List.of(flight));

        assertThat(result).isEmpty();
    }
}
