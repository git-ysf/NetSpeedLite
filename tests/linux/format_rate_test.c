/* Tests for the Linux edition's speed formatter.
 * Build and run from the repository root:
 *   gcc -std=c99 -Wall -Werror -o /tmp/format_rate_test tests/linux/format_rate_test.c -lm
 *   /tmp/format_rate_test
 */
#define main nsl_main
#include "../../platforms/linux/netspeedlite.c"
#undef main

#include <math.h>

static int fails = 0;

static void expect(double bytes_per_sec, UnitMode unit, const char *want) {
    char buf[64];
    format_rate_compact(bytes_per_sec, unit, buf, sizeof(buf));
    if (strcmp(buf, want) != 0) {
        printf("FAIL %.3f -> '%s', want '%s'\n", bytes_per_sec, buf, want);
        fails++;
    }
}

int main(void) {
    /* Bytes */
    expect(0, UNIT_BYTES, "0 B/s");
    expect(-5, UNIT_BYTES, "0 B/s");
    expect(NAN, UNIT_BYTES, "0 B/s");
    expect(1023, UNIT_BYTES, "1023 B/s");
    expect(1024, UNIT_BYTES, "1.00 KB/s");
    expect(999.99 * 1024, UNIT_BYTES, "999.99 KB/s");
    expect(1003.0 * 1024, UNIT_BYTES, "0.98 MB/s");
    expect(1023.99 * 1024, UNIT_BYTES, "1.00 MB/s");
    expect(1024.0 * 1024 * 1024 * 5000, UNIT_BYTES, "4.88 TB/s");

    /* Bits */
    expect(124.9, UNIT_BITS, "999 bps");
    expect(125, UNIT_BITS, "1.00 Kbps");
    expect(999999.0 / 8, UNIT_BITS, "1.00 Mbps");

    /* No value may print wider than "999.99 XB/s" (11 characters). */
    for (double b = 0; b < 1e13; b = b * 1.0007 + 1) {
        char buf[64];
        format_rate(b, UNIT_BYTES, buf, sizeof(buf));
        if (strlen(buf) > 11) { printf("WIDE '%s'\n", buf); fails++; break; }
        format_rate(b, UNIT_BITS, buf, sizeof(buf));
        if (strlen(buf) > 11) { printf("WIDE '%s'\n", buf); fails++; break; }
    }

    if (fails) {
        printf("%d failure(s)\n", fails);
        return 1;
    }
    printf("All tests passed.\n");
    return 0;
}
