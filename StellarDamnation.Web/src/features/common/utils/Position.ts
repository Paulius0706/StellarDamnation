export class Position {
  constructor(
    public readonly x: number,
    public readonly y: number,
  ) {}

  static zero(): Position {
    return new Position(0, 0);
  }

  add(other: Position): Position {
    return new Position(this.x + other.x, this.y + other.y);
  }

  subtract(other: Position): Position {
    return new Position(this.x - other.x, this.y - other.y);
  }

  half(): Position {
    return new Position(this.x / 2, this.y / 2);
  }

  equals(other: Position): boolean {
    return this.x === other.x && this.y === other.y;
  }

  toString(): string {
    return `(${this.x}, ${this.y})`;
  }
}