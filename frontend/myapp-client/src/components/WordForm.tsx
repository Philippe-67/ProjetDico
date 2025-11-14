import * as React from 'react';
import { useState, useEffect } from 'react';
import { WordService } from '../services/wordService';
import type { CreateWordRequest, SupportedLanguage, Word } from '../types';
import './WordForm.css';

interface WordFormProps {
  onWordCreated?: () => void;
  onError?: (msg: string) => void;
  wordId?: string;
}

const WordForm: React.FC<WordFormProps> = (props: WordFormProps) => {
  const { onWordCreated, onError, wordId } = props;
  const [form, setForm] = useState<CreateWordRequest>({
    sourceText: '',
    sourceLanguage: 'fr',
    targetText: '',
    targetLanguage: 'en',
  });
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [success, setSuccess] = useState(false);
  const [isEdit, setIsEdit] = useState(false);

  const languages: SupportedLanguage[] = ['fr', 'en', 'es', 'de', 'it', 'pt'];

  useEffect(() => {
    if (wordId) {
      setIsEdit(true);
      setLoading(true);
      WordService.getWordById(wordId)
        .then((word: Word) => {
          setForm({
            sourceText: word.sourceText,
            sourceLanguage: word.sourceLanguage,
            targetText: word.targetText,
            targetLanguage: word.targetLanguage,
          });
        })
        .catch(() => {
          setError('Impossible de charger le mot à éditer');
        })
        .finally(() => setLoading(false));
    }
  }, [wordId]);

  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement>) => {
    setForm({ ...form, [e.target.name]: e.target.value });
    setError(null);
    setSuccess(false);
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError(null);
    setSuccess(false);
    try {
      if (isEdit && wordId) {
        await WordService.updateWord({
          id: wordId,
          ...form
        });
        setSuccess(true);
        if (onWordCreated) onWordCreated();
      } else {
        await WordService.createWord(form);
        setSuccess(true);
        setForm({ ...form, sourceText: '', targetText: '' });
        if (onWordCreated) onWordCreated();
      }
    } catch (err) {
      const msg = err instanceof Error ? err.message : 'Erreur inconnue';
      setError(msg);
      if (onError) onError(msg);
    } finally {
      setLoading(false);
    }
  };

  return (
    <form className="word-form" onSubmit={handleSubmit}>
      <h3>{isEdit ? 'Modifier le mot' : 'Ajouter un mot'}</h3>
      <div>
        <label>Texte source</label>
        <input name="sourceText" value={form.sourceText} onChange={handleChange} required />
      </div>
      <div>
        <label>Langue source</label>
        <select name="sourceLanguage" value={form.sourceLanguage} onChange={handleChange}>
          {languages.map(lang => (
            <option key={lang} value={lang}>{lang}</option>
          ))}
        </select>
      </div>
      <div>
        <label>Traduction</label>
        <input name="targetText" value={form.targetText} onChange={handleChange} required />
      </div>
      <div>
        <label>Langue de traduction</label>
        <select name="targetLanguage" value={form.targetLanguage} onChange={handleChange}>
          {languages.map(lang => (
            <option key={lang} value={lang}>{lang}</option>
          ))}
        </select>
      </div>
      {error && <div className="form-error">{error}</div>}
      {success && <div className="form-success">Mot {isEdit ? 'modifié' : 'ajouté'} avec succès !</div>}
      <button type="submit" disabled={loading}>
        {loading ? 'Enregistrement...' : isEdit ? 'Enregistrer les modifications' : 'Ajouter'}
      </button>
    </form>
  );
};

export default WordForm;
