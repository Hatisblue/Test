package com.gridnine.testing.model;

import org.junit.jupiter.api.Test;

import java.time.LocalDateTime;

import static org.assertj.core.api.Assertions.assertThat;
import static org.assertj.core.api.Assertions.assertThatThrownBy;

class SegmentTest {

    @Test
    void shouldThrowExceptionWhenDepartureDateIsNull() {
        assertThatThrownBy(() -> new Segment(null, LocalDateTime.now()))
                .isInstanceOf(NullPointerException.class)
                .hasMessageContaining("Departure date cannot be null");
    }

    @Test
    void shouldThrowExceptionWhenArrivalDateIsNull() {
        assertThatThrownBy(() -> new Segment(LocalDateTime.now(), null))
                .isInstanceOf(NullPointerException.class)
                .hasMessageContaining("Arrival date cannot be null");
    }

    @Test
    void shouldCreateSegmentWithDates() {
        LocalDateTime departure = LocalDateTime.of(2025, 11, 18, 10, 0);
        LocalDateTime arrival = LocalDateTime.of(2025, 11, 18, 12, 0);

        Segment segment = new Segment(departure, arrival);

        assertThat(segment.getDepartureDate()).isEqualTo(departure);
        assertThat(segment.getArrivalDate()).isEqualTo(arrival);
    }

    @Test
    void shouldFormatToString() {
        LocalDateTime departure = LocalDateTime.of(2025, 11, 18, 10, 0);
        LocalDateTime arrival = LocalDateTime.of(2025, 11, 18, 12, 0);

        Segment segment = new Segment(departure, arrival);

        assertThat(segment.toString()).isEqualTo("[2025-11-18T10:00|2025-11-18T12:00]");
    }

    @Test
    void shouldImplementEqualsAndHashCode() {
        LocalDateTime departure = LocalDateTime.of(2025, 11, 18, 10, 0);
        LocalDateTime arrival = LocalDateTime.of(2025, 11, 18, 12, 0);

        Segment segment1 = new Segment(departure, arrival);
        Segment segment2 = new Segment(departure, arrival);

        assertThat(segment1).isEqualTo(segment2);
        assertThat(segment1.hashCode()).isEqualTo(segment2.hashCode());
    }
}
