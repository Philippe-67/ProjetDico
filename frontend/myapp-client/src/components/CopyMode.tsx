/**
 * Composant CopyMode - Mode d'apprentissage par recopie
 */

import * as React from 'react';
import { useState } from 'react';
import type { Word } from '../types';
import './CopyMode.css';

interface CopyModeProps {
  words: Word[];
  onComplete: (score: number, totalWords: number) => void;
  onExit: () => void;
}

const CopyMode: React.FC<CopyModeProps> = ({ words, onComplete, onExit }) => {
  const [currentIndex, setCurrentIndex] = useState(0);
  const [userInputs, setUserInputs] = useState<string[]>([]);
  const [score, setScore] = useState(0);
  const [feedback, setFeedback] = useState<'correct' | 'incorrect' | null>(null);
  const [showAnswer, setShowAnswer] = useState(false);
  const [repetitions, setRepetitions] = useState(2); // Nombre de répétitions choisi
  const [showSettings, setShowSettings] = useState(true); // Afficher les paramètres au début

  const currentWord = words[currentIndex];
  const progress = ((currentIndex + 1) / words.length) * 100;

  const checkAnswer = () => {
    let correctCount = 0;
    userInputs.forEach(input => {
      if (input.toLowerCase().trim() === currentWord.targetText.toLowerCase()) {
        correctCount++;
      }
    });
    
    const isCorrect = correctCount === repetitions;
    setFeedback(isCorrect ? 'correct' : 'incorrect');
    if (isCorrect) {
      setScore(score + 1);
    }
    setShowAnswer(true);
  };

  const nextWord = () => {
    if (currentIndex < words.length - 1) {
      setCurrentIndex(currentIndex + 1);
      setUserInputs(Array(repetitions).fill(''));
      setFeedback(null);
      setShowAnswer(false);
    } else {
      onComplete(score, words.length);
    }
  };

  const startLearning = () => {
    setShowSettings(false);
    setUserInputs(Array(repetitions).fill(''));
  };

  const handleInputChange = (index: number, value: string) => {
    const newInputs = [...userInputs];
    newInputs[index] = value;
    setUserInputs(newInputs);
  };

  if (!currentWord) return null;

  // Écran de paramètres
  if (showSettings) {
    return (
      <div className="copy-mode-container">
        <div className="copy-mode-header">
          <h2>Mode Recopie - Paramètres</h2>
          <button className="exit-btn" onClick={onExit}>×</button>
        </div>
        <div className="copy-mode-content">
          <div style={{ textAlign: 'center', padding: '2rem' }}>
            <h3>Combien de fois voulez-vous recopier chaque mot ?</h3>
            <div style={{ margin: '2rem 0' }}>
              {[2, 3, 5].map(num => (
                <button
                  key={num}
                  onClick={() => setRepetitions(num)}
                  style={{
                    margin: '0 1rem',
                    padding: '1rem 2rem',
                    backgroundColor: repetitions === num ? '#007bff' : '#f8f9fa',
                    color: repetitions === num ? 'white' : 'black',
                    border: '1px solid #ccc',
                    borderRadius: '6px',
                    cursor: 'pointer'
                  }}
                >
                  {num} fois
                </button>
              ))}
            </div>
            <p>Plus de répétitions = meilleur apprentissage !</p>
            <button 
              onClick={startLearning}
              style={{
                padding: '1rem 2rem',
                backgroundColor: '#28a745',
                color: 'white',
                border: 'none',
                borderRadius: '6px',
                cursor: 'pointer',
                fontSize: '1.1rem'
              }}
            >
              Commencer l'apprentissage
            </button>
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="copy-mode-container">
      <div className="copy-mode-header">
        <h2>Mode Recopie</h2>
        <div className="progress-bar">
          <div className="progress-fill" style={{ width: `${progress}%` }}></div>
        </div>
        <span className="progress-text">{currentIndex + 1} / {words.length}</span>
        <button className="exit-btn" onClick={onExit}>×</button>
      </div>

      <div className="copy-mode-content">
        <div className="word-display">
          <div className="source-word">
            <span className="language-badge">{currentWord.sourceLanguage}</span>
            <h3>{currentWord.sourceText}</h3>
          </div>
          <div className="target-word" style={{ marginTop: '1rem', padding: '1rem', backgroundColor: '#f8f9fa', borderRadius: '6px' }}>
            <span className="language-badge">{currentWord.targetLanguage}</span>
            <p style={{ fontSize: '1.2rem', margin: '0.5rem 0', color: '#666' }}>
              <strong>{currentWord.targetText}</strong>
            </p>
            <small style={{ color: '#888' }}>
              Recopiez {repetitions} fois pour mémoriser
            </small>
          </div>
        </div>

        <div className="input-section">
          <label>Recopiez la traduction {repetitions} fois :</label>
          {userInputs.map((input, index) => (
            <input
              key={index}
              type="text"
              value={input}
              onChange={(e) => handleInputChange(index, e.target.value)}
              disabled={showAnswer}
              placeholder={`Recopie ${index + 1}...`}
              style={{ 
                width: '100%', 
                margin: '0.5rem 0', 
                padding: '0.5rem',
                border: '1px solid #ccc',
                borderRadius: '4px'
              }}
            />
          ))}
        </div>

        {feedback && (
          <div className={`feedback ${feedback}`}>
            {feedback === 'correct' ? '✓ Correct !' : '✗ Incorrect'}
            {showAnswer && (
              <div className="correct-answer">
                Réponse correcte : <strong>{currentWord.targetText}</strong>
              </div>
            )}
          </div>
        )}

        <div className="action-buttons">
          {!showAnswer ? (
            <button 
              className="check-btn" 
              onClick={checkAnswer} 
              disabled={userInputs.some(input => !input.trim())}
            >
              Vérifier
            </button>
          ) : (
            <button className="next-btn" onClick={nextWord}>
              {currentIndex < words.length - 1 ? 'Suivant' : 'Terminer'}
            </button>
          )}
        </div>

        <div className="score">Score : {score} / {currentIndex + (showAnswer ? 1 : 0)}</div>
      </div>
    </div>
  );
};

export default CopyMode;