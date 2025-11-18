package com.gridnine.testing.model;

import org.junit.jupiter.api.Test;

import java.time.LocalDateTime;
import java.util.Collections;
import java.util.List;

import static org.assertj.core.api.Assertions.assertThat;
import static org.assertj.core.api.Assertions.assertThatThrownBy;

class FlightTest {

    @Test
    void shouldThrowExceptionWhenSegmentsIsNull() {
        assertThatThrownBy(() -> new Flight(null))
                .isInstanceOf(NullPointerException.class)
                .hasMessageContaining("Segments cannot be null");
    }

    @Test
    void shouldThrowExceptionWhenSegmentsIsEmpty() {
        assertThatThrownBy(() -> new Flight(Collections.emptyList()))
                .isInstanceOf(IllegalArgumentException.class)
                .hasMessageContaining("must have at least one segment");
    }

    @Test
    void shouldCreateFlightWithSegments() {
        LocalDateTime now = LocalDateTime.now();
        Segment segment = new Segment(now, now.plusHours(2));
        Flight flight = new Flight(List.of(segment));

        assertThat(flight.getSegments()).containsExactly(segment);
    }

    @Test
    void shouldReturnImmutableSegmentsList() {
        LocalDateTime now = LocalDateTime.now();
        Segment segment = new Segment(now, now.plusHours(2));
        Flight flight = new Flight(List.of(segment));

        List<Segment> segments = flight.getSegments();

        assertThatThrownBy(() -> segments.add(new Segment(now, now.plusHours(3))))
                .isInstanceOf(UnsupportedOperationException.class);
    }

    @Test
    void shouldImplementEqualsAndHashCode() {
        LocalDateTime now = LocalDateTime.now();
        Segment segment = new Segment(now, now.plusHours(2));

        Flight flight1 = new Flight(List.of(segment));
        Flight flight2 = new Flight(List.of(segment));

        assertThat(flight1).isEqualTo(flight2);
        assertThat(flight1.hashCode()).isEqualTo(flight2.hashCode());
    }
}
