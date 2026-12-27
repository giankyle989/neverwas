"""Overlay measured landmarks from three matched views. See ../SKILL.md for the CSV."""
import argparse
import csv
from math import dist, isfinite
from pathlib import Path
from xml.sax.saxutils import escape


VIEWS = ('reference', 'before', 'after')
HEADER = ['name'] + [f'{view}_{axis}' for view in VIEWS for axis in 'xy']


def read_points(source):
    rows = {}
    reader = csv.reader(source, strict=True)
    if next(reader, None) != HEADER:
        raise ValueError('expected CSV header ' + ','.join(HEADER))
    for row in reader:
        if not row:
            continue
        name = row[0].strip()
        if len(row) != len(HEADER) or not name or not name.isprintable() or name in rows:
            raise ValueError(f'line {reader.line_num} needs a unique printable name and six coordinates')
        values = [float(x) for x in row[1:]]
        if not all(map(isfinite, values)):
            raise ValueError(f'non-finite coordinate on line {reader.line_num}')
        rows[name] = list(zip(values[::2], values[1::2]))
    if list(rows)[:2] != ['origin', 'top'] or len(rows) < 3:
        raise ValueError('supply origin, top and at least one measured landmark in order')
    origins = rows.pop('origin')
    heights = [base[1]-top[1] for base, top in zip(origins, rows.pop('top'))]
    if any(not isfinite(h) or h <= 0 for h in heights):
        raise ValueError('the top must be above the origin in each view')
    # Use one vertical scale per image. Preserve lateral differences and aspect ratio.
    for name, points in rows.items():
        coords = [((x-x0)/h*100, (y-y0)/h*100)
                  for (x, y), (x0, y0), h in zip(points, origins, heights)]
        if not all(isfinite(v) for p in coords for v in p):
            raise ValueError(f'non-finite calibrated coordinate for {name}')
        rows[name] = coords
    return rows


def overlay(rows):
    colors = ('#17292f', '#b74c25', '#07776b')
    xs, ys = zip(*(p for points in rows.values() for p in points))
    left, right = min(-50, min(xs)-4), max(50, max(xs)+4)
    top, bottom = min(-100, min(ys)-4), max(0, max(ys)+4)
    yield (f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="{left} {top-10} '
           f'{right-left} {bottom-top+12}" width="720" font-family="sans-serif" font-size="3">')
    yield f'<rect x="{left}" y="{top-10}" width="{right-left}" height="{bottom-top+12}" fill="#fffdf6"/>'
    for i, (label, color) in enumerate(zip(VIEWS, colors)):
        yield f'<text x="{left+3+i*28}" y="{top-4}" fill="{color}">{label}</text>'
    yield f'<path d="M0 {top}V0 M{left} 0H{right}" stroke="#b3b3b3" stroke-width=".2"/>'
    for name, points in rows.items():
        yield f'<g><title>{escape(name)}</title>'
        x, y = points[0]
        for (px, py), color in zip(points[1:], colors[1:]):
            yield f'<path d="M{x} {y}L{px} {py}" stroke="{color}" stroke-width=".25"/>'
        for (px, py), color, r in zip(points, colors, (1.4, .95, .5)):
            yield f'<circle cx="{px}" cy="{py}" r="{r}" fill="{color}"/>'
        yield '</g>'
    yield '</svg>'


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('csv', type=Path)
    parser.add_argument('svg', type=Path, help='new SVG path for the overlay')
    args = parser.parse_args()
    try:
        with args.csv.open(encoding='utf-8-sig', newline='') as source:
            rows = read_points(source)
        image = '\n'.join(overlay(rows))
        with args.svg.open('x', encoding='utf-8') as target:
            target.write(image + '\n')
    except (OSError, ValueError, csv.Error) as error:
        parser.error(str(error))
    print('Distance from reference (% of calibrated height)')
    print('  Before    After   Change   Landmark')
    for name, (ref, old, new) in rows.items():
        before, after = dist(ref, old), dist(ref, new)
        print(f'{before:8.3f} {after:8.3f} {after-before:+8.3f}   {name}')


if __name__ == '__main__':
    main()
