import enUs from '../../../../public/i18n/en-US.json';
import esEs from '../../../../public/i18n/es-ES.json';
import ptBr from '../../../../public/i18n/pt-BR.json';

function leafKeys(value: unknown, prefix = ''): string[] {
  if (value === null || typeof value !== 'object' || Array.isArray(value)) return prefix ? [prefix] : [];
  return Object.entries(value as Record<string, unknown>).flatMap(([key, child]) => {
    const path = prefix ? `${prefix}.${key}` : key;
    return child !== null && typeof child === 'object' && !Array.isArray(child) ? leafKeys(child, path) : [path];
  });
}

describe('financial profile i18n', () => {
  const reference = leafKeys(ptBr.financialProfile).sort();

  it('should match en-US and es-ES', () => {
    expect(leafKeys(enUs.financialProfile).sort()).toEqual(reference);
    expect(leafKeys(esEs.financialProfile).sort()).toEqual(reference);
  });
});
