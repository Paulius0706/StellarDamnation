import { useEffect, useRef, useState } from 'react'
import { Position } from './utils/Position'
import './GameDisplay.css'

interface GameDisplayProps {
  /** Position of the game origin within this display. Defaults to (0, 0). */
  gamePosition?: Position
}

function GameDisplay({ gamePosition = Position.zero() }: GameDisplayProps) {
  const containerRef = useRef<HTMLDivElement>(null)
  const [size, setSize] = useState<Position>(Position.zero())

  useEffect(() => {
    const element = containerRef.current
    if (!element) return

    const updateSize = () => {
      const rect = element.getBoundingClientRect()
      setSize(new Position(rect.width, rect.height))
    }

    updateSize()
    const observer = new ResizeObserver(updateSize)
    observer.observe(element)
    return () => observer.disconnect()
  }, [])

  const center = size.half()
  const centerRelativeToGame = center.subtract(gamePosition)
  const bottomLeft = new Position(0, size.y)
  const bottomLeftRelativeToGame = bottomLeft.subtract(gamePosition)

  return (
    <div className="game-display" ref={containerRef}>
      <div className="game-display-info">
        <span>
          size: {Math.round(size.x)} &times; {Math.round(size.y)}
        </span>
        <span>center: {center.toString()}</span>
        <span>center (rel. to game): {centerRelativeToGame.toString()}</span>
        <span>
          bottom left (rel. to game): {bottomLeftRelativeToGame.toString()}
        </span>
      </div>
    </div>
  )
}

export default GameDisplay