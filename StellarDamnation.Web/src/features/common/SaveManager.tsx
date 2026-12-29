import { useEffect, useState } from 'react'
import './SaveManager.css'

interface SaveGameSummary {
  name: string
  createdAt: string
  updatedAt: string
  sizeBytes: number
}

const API_BASE = import.meta.env.VITE_API_URL || 'http://localhost:5000'

function SaveManager() {
  const [saves, setSaves] = useState<SaveGameSummary[]>([])
  const [selectedSaveName, setSelectedSaveName] = useState<string | null>(null)
  const [newSaveName, setNewSaveName] = useState('')
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState<string | null>(null)

  const fetchSaves = async () => {
    try {
      const response = await fetch(`${API_BASE}/api/Saves`)
      if (!response.ok) throw new Error('Failed to fetch saves')
      const data = await response.json()
      setSaves(data)
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Unknown error')
    }
  }

  useEffect(() => {
    fetchSaves()
  }, [])

  const handleLoad = async () => {
    if (!selectedSaveName) return
    setLoading(true)
    setError(null)
    try {
      // Here you would load the save into your game
      console.log('Loading save:', selectedSaveName)
      alert(`Loaded save: ${selectedSaveName}`)
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Unknown error')
    } finally {
      setLoading(false)
    }
  }

  const handleAdd = async () => {
    if (!newSaveName.trim()) return
    setLoading(true)
    setError(null)
    try {
      const response = await fetch(`${API_BASE}/api/Saves/${encodeURIComponent(newSaveName.trim())}`, {
        method: 'POST'
      })
      if (!response.ok) {
        const text = await response.text()
        throw new Error(text || 'Failed to create save')
      }
      setNewSaveName('')
      await fetchSaves()
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Unknown error')
    } finally {
      setLoading(false)
    }
  }

  const handleDelete = async () => {
    if (!selectedSaveName) return
    if (!confirm('Are you sure you want to delete this save?')) return
    setLoading(true)
    setError(null)
    try {
      const response = await fetch(`${API_BASE}/api/Saves/${encodeURIComponent(selectedSaveName)}`, {
        method: 'DELETE'
      })
      if (!response.ok) throw new Error('Failed to delete save')
      setSelectedSaveName(null)
      await fetchSaves()
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Unknown error')
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="save-manager">
      <div className="save-manager-controls">
        <select
          value={selectedSaveName ?? ''}
          onChange={(e) => setSelectedSaveName(e.target.value || null)}
          className="save-select"
        >
          <option value="">Select a save...</option>
          {saves.map((save) => (
            <option key={save.name} value={save.name}>
              {save.name} ({new Date(save.updatedAt).toLocaleString()})
            </option>
          ))}
        </select>

        <button
          onClick={handleLoad}
          disabled={!selectedSaveName || loading}
          className="save-button"
        >
          Load
        </button>

        <button
          onClick={handleDelete}
          disabled={!selectedSaveName || loading}
          className="save-button save-button-delete"
        >
          Delete
        </button>
      </div>

      <div className="save-manager-add">
        <input
          type="text"
          placeholder="New save name..."
          value={newSaveName}
          onChange={(e) => setNewSaveName(e.target.value)}
          className="save-input"
        />
        <button
          onClick={handleAdd}
          disabled={!newSaveName.trim() || loading}
          className="save-button save-button-add"
        >
          Add
        </button>
      </div>

      {error && <div className="save-error">{error}</div>}
    </div>
  )
}

export default SaveManager