package com.gridnine.testing.filter;

import com.gridnine.testing.model.Flight;
import com.gridnine.testing.model.Segment;
import org.junit.jupiter.api.Test;

import java.time.LocalDateTime;
import java.util.List;

import static org.assertj.core.api.Assertions.assertThat;
import static org.assertj.core.api.Assertions.assertThatThrownBy;

class ExcessiveGroundTimeFilterTest {

    @Test
    void shouldThrowExceptionForNegativeGroundTime() {
        assertThatThrownBy(() -> new ExcessiveGroundTimeFilter(-1))
                .isInstanceOf(IllegalArgumentException.class)
                .hasMessageContaining("cannot be negative");
    }

    @Test
    void shouldKeepSingleSegmentFlights() {
        ExcessiveGroundTimeFilter filter = new ExcessiveGroundTimeFilter(2);
        LocalDateTime now = LocalDateTime.now();

        Flight flight = new Flight(List.of(new Segment(now, now.plusHours(2))));

        List<Flight> result = filter.filter(List.of(flight));

        assertThat(result).containsExactly(flight);
    }

    @Test
    void shouldFilterOutFlightsWithExcessiveGroundTime() {
        ExcessiveGroundTimeFilter filter = new ExcessiveGroundTimeFilter(2);
        LocalDateTime now = LocalDateTime.now();

        Flight validFlight = new Flight(List.of(
                new Segment(now, now.plusHours(2)),
                new Segment(now.plusHours(3), now.plusHours(5))
        ));

        Flight invalidFlight = new Flight(List.of(
                new Segment(now, now.plusHours(2)),
                new Segment(now.plusHours(5), now.plusHours(7))
        ));

        List<Flight> result = filter.filter(List.of(validFlight, invalidFlight));

        assertThat(result).containsExactly(validFlight);
    }

    @Test
    void shouldHandleExactlyMaxGroundTime() {
        ExcessiveGroundTimeFilter filter = new ExcessiveGroundTimeFilter(2);
        LocalDateTime now = LocalDateTime.now();

        Flight flight = new Flight(List.of(
                new Segment(now, now.plusHours(2)),
                new Segment(now.plusHours(4), now.plusHours(6))
        ));

        List<Flight> result = filter.filter(List.of(flight));

        assertThat(result).containsExactly(flight);
    }

    @Test
    void shouldFilterMultipleSegmentsWithExcessiveGroundTime() {
        ExcessiveGroundTimeFilter filter = new ExcessiveGroundTimeFilter(2);
        LocalDateTime now = LocalDateTime.now();

        Flight flight = new Flight(List.of(
                new Segment(now, now.plusHours(2)),
                new Segment(now.plusHours(3), now.plusHours(4)),
                new Segment(now.plusHours(7), now.plusHours(8))
        ));

        List<Flight> result = filter.filter(List.of(flight));

        assertThat(result).isEmpty();
    }
}
