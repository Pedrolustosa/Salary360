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

  it('should expose namespaces used by the dashboard cards in all locales', () => {
    const namespaces = [
      'allocation',
      'financing',
      'investments',
      'netWorth',
      'upcoming',
      'competence',
      'shortcuts',
    ] as const;
    for (const namespace of namespaces) {
      expect(Object.keys(ptBr.dashboard[namespace]).length).toBeGreaterThan(0);
      expect(leafKeys(enUs.dashboard[namespace]).sort()).toEqual(leafKeys(ptBr.dashboard[namespace]).sort());
      expect(leafKeys(esEs.dashboard[namespace]).sort()).toEqual(leafKeys(ptBr.dashboard[namespace]).sort());
    }
  });

  it('should expose financial profile dashboard keys in all locales', () => {
    const paths = [
      leafKeys(ptBr.financialProfile.dashboard).sort(),
      leafKeys(ptBr.financialProfile.indicators).sort(),
      leafKeys(ptBr.financialProfile.status).sort(),
    ];
    expect(leafKeys(enUs.financialProfile.dashboard).sort()).toEqual(paths[0]);
    expect(leafKeys(esEs.financialProfile.dashboard).sort()).toEqual(paths[0]);
    expect(leafKeys(enUs.financialProfile.indicators).sort()).toEqual(paths[1]);
    expect(leafKeys(esEs.financialProfile.indicators).sort()).toEqual(paths[1]);
    expect(leafKeys(enUs.financialProfile.status).sort()).toEqual(paths[2]);
    expect(leafKeys(esEs.financialProfile.status).sort()).toEqual(paths[2]);
  });
});