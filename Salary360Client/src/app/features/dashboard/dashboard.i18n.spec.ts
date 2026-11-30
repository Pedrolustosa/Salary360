import enUs from '../../../../public/i18n/en-US.json';
import esEs from '../../../../public/i18n/es-ES.json';
import ptBr from '../../../../public/i18n/pt-BR.json';

function leafKeys(value: unknown, prefix = ''): string[] {
  if (value === null || typeof value !== 'object' || Array.isArray(value)) {
    return prefix ? [prefix] : [];
  }
  return Object.entries(value as Record<string, unknown>).flatMap(([key, child]) => {
    const path = prefix ? `${prefix}.${key}` : key;
    if (child !== null && typeof child === 'object' && !Array.isArray(child)) {
      return leafKeys(child, path);
    }
    return [path];
  });
}

describe('dashboard i18n keys', () => {
  const reference = leafKeys(ptBr.dashboard).sort();

  it('should expose the same dashboard keys in pt-BR', () => {
    for (const key of reference) {
      const parts = key.split('.');
      let node: unknown = ptBr.dashboard;
      for (const part of parts) {
        node = (node as Record<string, unknown>)[part];
      }
      expect(node).toBeTruthy();
    }
  });

  it('should match dashboard keys in en-US', () => {
    expect(leafKeys(enUs.dashboard).sort()).toEqual(reference);
  });

  it('should match dashboard keys in es-ES', () => {
    expect(leafKeys(esEs.dashboard).sort()).toEqual(reference);
  });

  it('should include every attention code in all locales', () => {
    const codes = Object.keys(ptBr.dashboard.attention.codes).sort();
    expect(Object.keys(enUs.dashboard.attention.codes).sort()).toEqual(codes);
    expect(Object.keys(esEs.dashboard.attention.codes).sort()).toEqual(codes);
  });
});